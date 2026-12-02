using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Three.iMotions.Editor {
    /// <summary>
    /// Installs the packages bundled in Packages~ (iMotions Core and the Varjo XR Plugin).
    /// The tarballs are copied to the project's Packages folder and installed from there: this package itself
    /// lives in Library/PackageCache, which Unity treats as an invalid location for a package's source, and which
    /// is gone when Library is deleted. Projects that still install them from Library/PackageCache are moved over.
    /// Package Manager only allows one change at a time, so on Unity 2021.2 and newer all missing packages are
    /// added in one request. On older versions they are added one after the other, waiting for Unity to finish
    /// its own package refresh in between. If a domain reload interrupts this, the installer starts again and
    /// continues with the packages that are still missing.
    /// </summary>
    internal static class Installer
    {
        private static readonly string PACKAGE_NAME = "com.threespacelab.imotions.varjointegration";
        private static readonly string PACKAGE_FOLDER = $"Packages/{PACKAGE_NAME}/Packages~";

        /// <summary>
        /// Pattern for detecting the package name and version from the included folder
        /// </summary>
        private static readonly Regex _packageRegex =
            new Regex(@"(?<packageName>[a-zA-Z\.]+)-(?<version>([0-9]+\.){2}[0-9]+)");

        private static ListRequest _listRequest;
        private static readonly Queue<string> _pending = new Queue<string>();
#if UNITY_2021_2_OR_NEWER
        private static AddAndRemoveRequest _addRequest;
#else
        /// <summary>Seconds Unity has to be idle after an add before the next add starts.</summary>
        private const double IDLE_SECONDS = 3.0;
        private static AddRequest _addRequest;
        private static double _idleSince = -1;
#endif

        [InitializeOnLoadMethod]
        private static void InstallPackagesIfNeeded() {
            if (_listRequest != null || _addRequest != null) return;
            _listRequest = Client.List(true, true);
            EditorApplication.update += _Update;
        }

        private static void _Update() {
            // wait for the list of installed packages, then queue the bundled packages that are missing
            if (_listRequest != null) {
                if (!_listRequest.IsCompleted) return;
                if (_listRequest.Status == StatusCode.Failure) {
                    Debug.LogError($"[3sl] Could not list installed packages: {_listRequest.Error?.message}");
                    _Stop();
                    return;
                }
                _QueueMissingPackages(_listRequest.Result);
                _listRequest = null;
            }

            // wait for the current request to finish
            if (_addRequest != null) {
                if (!_addRequest.IsCompleted) return;
                if (_addRequest.Status == StatusCode.Failure) {
                    Debug.LogError($"[3sl] Could not install bundled packages: {_addRequest.Error?.message}");
                    _Stop();
                    return;
                }
#if UNITY_2021_2_OR_NEWER
                Debug.Log("[3sl] Installed bundled packages");
#else
                Debug.Log($"[3sl] Installed package {_addRequest.Result.name}@{_addRequest.Result.version}");
#endif
                _addRequest = null;
            }

            if (_pending.Count == 0) {
                _Stop();
                return;
            }

#if UNITY_2021_2_OR_NEWER
            _addRequest = Client.AddAndRemove(_pending.ToArray());
            _pending.Clear();
#else
            // Unity refreshes its packages after each add; adding the next one during that refresh fails
            if (EditorApplication.isUpdating || EditorApplication.isCompiling) {
                _idleSince = -1;
                return;
            }
            if (_idleSince < 0) _idleSince = EditorApplication.timeSinceStartup;
            if (EditorApplication.timeSinceStartup - _idleSince < IDLE_SECONDS) return;
            _idleSince = -1;
            _addRequest = Client.Add(_pending.Dequeue());
#endif
        }

        private static void _QueueMissingPackages(PackageCollection installedPackages) {
            var projectPackagesFolder = Path.GetFullPath("Packages");
            // sorted so the order is the same on every machine (iMotions Core before the Varjo XR Plugin)
            var files = Directory.GetFiles(Path.GetFullPath(PACKAGE_FOLDER)).OrderBy(f => f, StringComparer.OrdinalIgnoreCase);
            foreach (var file in files) {
                var m = _packageRegex.Match(Path.GetFileNameWithoutExtension(file));
                if (!m.Success) continue;

                var (name, version) = (m.Groups["packageName"].Value, new Version(m.Groups["version"].Value));
                var installed = installedPackages.FirstOrDefault(info =>
                    info.name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
                // older versions of this installer installed the bundled packages straight from Library/PackageCache
                var installedFromCache = installed != null &&
                    installed.packageId.Replace('\\', '/').IndexOf("/Library/PackageCache/", StringComparison.OrdinalIgnoreCase) >= 0;
                // an installed version that can't be compared (e.g. a preview version) counts as installed, so it isn't replaced
                if (installed != null && !installedFromCache &&
                    (!Version.TryParse(installed.version, out var installedVersion) || installedVersion >= version)) continue;

                var fileName = Path.GetFileName(file);
                var target = Path.Combine(projectPackagesFolder, fileName);
                if (!_SameFile(file, target)) File.Copy(file, target, true);

                Debug.Log(installedFromCache
                    ? $"[3sl] Moving bundled package {name}@{version} from Library/PackageCache to Packages/{fileName}"
                    : $"[3sl] Package {name} not installed--installing bundled package {name}@{version}");
                // a relative file: path is relative to the project's Packages folder
                _pending.Enqueue($"file:{fileName}");
            }
        }

        private static bool _SameFile(string a, string b) {
            if (!File.Exists(b)) return false;
            if (new FileInfo(a).Length != new FileInfo(b).Length) return false;
            return File.ReadAllBytes(a).SequenceEqual(File.ReadAllBytes(b));
        }

        private static void _Stop() {
            EditorApplication.update -= _Update;
            _listRequest = null;
            _addRequest = null;
            _pending.Clear();
        }
    }
}

# iMotions Vive Pro Eye Integration

Unity package that sends eye tracking data from an HTC Vive Pro Eye to iMotions.
It is used together with the Vive SRanipal Eye SDK for Unity, which is also on this branch.

## Versions

| Folder | Package | Unity | SRanipal Eye SDK | SteamVR Unity Plugin (optional) |
| --- | --- | --- | --- | --- |
| [v1.5](v1.5) | `iMotions-ViveProEye-integration-v1.5.unitypackage` | 2019.4 or 2020.3 | 1.3.2.0 | 2.7.x |
| [v1.2](v1.2) | `iMotions-ViveProEye-integration.1.2.unitypackage` | 2017.4.17 or newer | 1.0.1.0 | 1.2.3 |

Use v1.5 unless your project is tied to the older Unity and SDK versions.

## Install

1. Open the folder of the version you need and download the `.unitypackage` file.
2. Follow "Steps for setting up your project" in that folder's README:
   - [v1.5 README](v1.5/README.md)
   - [v1.2 README](v1.2/README.md)

## Vive SRanipal SDK

The SRanipal SDK is made by HTC. [sranipal-sdk](sranipal-sdk) holds `SDK-v1.3.3.0.zip` (389 MB), unchanged.

1. Open [sranipal-sdk/SDK-v1.3.3.0.zip](sranipal-sdk/SDK-v1.3.3.0.zip) and click the download button.
2. Unzip it. The file to import into Unity is `SDK/02_Unity/Vive-SRanipal-Unity-Plugin.unitypackage`.

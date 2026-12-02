// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using UnityEditor;
using UnityEngine;

using Three.VarjoIntegration.Settings;
using System.IO;
using Three.iMotions.Editor;

namespace Three.VarjoIntegration.Editor {
    /// <summary>
    /// Manager class for <see cref="VarjoIntegrationSettings"/>, which manages ensuring the creation of a singleton settings object and the Editor GUI
    /// for that settings object.
    /// </summary>
    [InitializeOnLoad]
    internal class VarjoIntegrationSettingsManager : SettingsProvider {
        #region Static setting provider configuration
        private static VarjoIntegrationSettingsManager _instance;

        static VarjoIntegrationSettingsManager() {
            GetOrCreate();
            _ = settings;
        }

        [SettingsProvider]
        static SettingsProvider GetOrCreate() {
            if (_instance == null) {
                _instance = new VarjoIntegrationSettingsManager("iMotions Varjo Integration", "Project/3SL/iMotions Varjo Integration");
            }
            return _instance;
        }

        internal static VarjoIntegrationSettings settings {
            get {
                VarjoIntegrationSettings settings = null;
                EditorBuildSettings.TryGetConfigObject(VarjoIntegrationSettings.SETTINGS_KEY, out settings);

                if (settings == null) {
                    lock (_instance) {
                        EditorBuildSettings.TryGetConfigObject(VarjoIntegrationSettings.SETTINGS_KEY, out settings);

                        // if there's no settings object in the EditorBuildSettings, AND we fail to find an existing asset of our settings type somewhere else in the project,
                        // then create a new settings asset at the default settings asset path
                        if (settings == null && !EditorAssetUtil.TryFindAssetOfType(out settings)) {
                            settings = ScriptableObject.CreateInstance(typeof(VarjoIntegrationSettings)) as VarjoIntegrationSettings;

                            // ensure the settings directory has been created
                            var settingsDirectory = Path.GetDirectoryName(VarjoIntegrationSettings.DEFAULT_SETTINGS_ASSET_PATH);
                            if (!Directory.Exists(settingsDirectory)) Directory.CreateDirectory(settingsDirectory);

                            AssetDatabase.CreateAsset(settings, VarjoIntegrationSettings.DEFAULT_SETTINGS_ASSET_PATH);
                        }
                        // add the settings asset as a config object, overwriting any existing value
                        EditorBuildSettings.AddConfigObject(VarjoIntegrationSettings.SETTINGS_KEY, settings, true);
                    }
                }

                // set the object we created or found as the instance
                VarjoIntegrationSettings.Instance = settings;

                return settings;
            }
        }
        #endregion

        #region SettingsProvider Implementation
        private SerializedObject _settingsWrapper;
        private SerializedProperty _targetHeadsetModelProperty, _isHandTrackingEnabledProperty, _gazeTriggerLayerMask,
            _calibrationShortcut, _gazeOutputFilterType, _gazeOutputFrequency;
        private VarjoIntegrationSettingsManager(string label, string path, SettingsScope scope = SettingsScope.Project) : base(path, scope) {
            this.label = label;
        }

        private SerializedObject _GetOrCreateSettingsWrapper(ScriptableObject settings) {
            if (_settingsWrapper == null && settings != null) {
                _settingsWrapper = new SerializedObject(settings);
                _targetHeadsetModelProperty = _settingsWrapper.FindProperty(nameof(VarjoIntegrationSettings.targetHeadsetModel));
                _isHandTrackingEnabledProperty = _settingsWrapper.FindProperty(nameof(VarjoIntegrationSettings.enableHandTracking));
                _gazeOutputFilterType = _settingsWrapper.FindProperty(nameof(VarjoIntegrationSettings.gazeOutputFilterType));
                _gazeOutputFrequency = _settingsWrapper.FindProperty(nameof(VarjoIntegrationSettings.gazeOutputFrequency));
                _calibrationShortcut = _settingsWrapper.FindProperty(nameof(VarjoIntegrationSettings.calibrationShortcut));

            }
            return _settingsWrapper;
        }

        public override void OnGUI(string searchContext) {
            var settingsWrapper = _GetOrCreateSettingsWrapper(settings);
            if (settingsWrapper != null && settingsWrapper.targetObject != null) {
                settingsWrapper.Update();

                // basic settings
                EditorGUILayout.PropertyField(_calibrationShortcut);
                EditorGUILayout.PropertyField(_gazeOutputFilterType);
                EditorGUILayout.PropertyField(_gazeOutputFrequency);
                if (!settings.IsOutputFrequencySupported()) {
                    EditorGUILayout.HelpBox("Current target device does not support selected eye tracking frequency", MessageType.Error);
                }

                EditorGUILayout.PropertyField(_targetHeadsetModelProperty);
                //EditorGUILayout.PropertyField(_gazeTriggerLayerMask);

                // hand tracking-related settings
                var haveHandTrackingDefine = ScriptingDefineUtil.IsSymbolSetForCurrentBuildTarget(VarjoIntegrationSettings.USE_HAND_TRACKING_DEFINE);
                EditorGUI.BeginDisabledGroup(!settings.IsHandTrackingSupported());
                {
                    EditorGUILayout.PropertyField(_isHandTrackingEnabledProperty);

                    // make sure we don't have hand tracking enabled if it's not supported
                    _isHandTrackingEnabledProperty.boolValue = _isHandTrackingEnabledProperty.boolValue && settings.IsHandTrackingSupported();

                    // if the current hand tracking state is different from the hand tracking define state, fix that
                    if (_isHandTrackingEnabledProperty.boolValue != haveHandTrackingDefine) {
                        if (_isHandTrackingEnabledProperty.boolValue) ScriptingDefineUtil.AddSymbolForCurrentBuildTarget(VarjoIntegrationSettings.USE_HAND_TRACKING_DEFINE);
                        else ScriptingDefineUtil.RemoveSymbolForCurrentBuildTarget(VarjoIntegrationSettings.USE_HAND_TRACKING_DEFINE);
                    }
                }
                EditorGUI.EndDisabledGroup();

                settingsWrapper.ApplyModifiedProperties();
            }

            base.OnGUI(searchContext);
        }
        #endregion
    }
}

// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System;
using System.Collections.Generic;
using UnityEngine;
using Varjo.XR;
using Three.iMotions.Util;

namespace Three.VarjoIntegration.Settings {
    /// <summary>
    /// Project-wide settings pertaining to the iMotion Varjo Integration library.
    /// </summary>
    [ScriptableObjectSingleton(SETTINGS_KEY)]
    class VarjoIntegrationSettings : ScriptableObject {
        internal const string SETTINGS_KEY = "com.threespacelab.imotions.varjo.settings";
        internal const string DEFAULT_SETTINGS_ASSET_PATH = "Assets/Settings/VarjoIntegrationSettings.asset";
        internal const string USE_HAND_TRACKING_DEFINE = "THREE_USE_HAND_TRACKING";

        private static VarjoIntegrationSettings _instance;

        /// <summary>
        /// Singleton instance of the settings object.
        /// </summary>
        public static VarjoIntegrationSettings Instance {
            get {
                if (_instance == null) throw new ApplicationException($"VarjoIntegrationSettings object was not preloaded. Make sure it is added to the preloaded assets list by the build preprocessor.");
                return _instance;
            }
#if UNITY_EDITOR
            internal set {
                _instance = value;
            }
#endif
        }


        [Tooltip("Which headset compatibility mode to use for this project. Choose the headset you use (VR-1, VR-2, VR-2 Pro, VR-3, Aero, XR-3 or XR-4). No XR-specific features (such as video pass-through) are supported.")]
        [SerializeField] internal VarjoHeadsetModel targetHeadsetModel;
        public VarjoHeadsetModel TargetHeadset => targetHeadsetModel;

        [Tooltip("Whether or not to enable hand tracking. ")]
        [SerializeField] internal bool enableHandTracking;
        public bool IsHandTrackingEnabled => enableHandTracking;

        [Tooltip("Keyboard shortcut to use to trigger the full calibration sequence.")]
        [SerializeField] internal KeyCode calibrationShortcut = KeyCode.F1;
        public KeyCode CalibrationShortcut => calibrationShortcut;

        [Tooltip("Gaze output filtering (smoothing) corresponds to Varjo's built-in gaze smoothing. Set to 'Standard' to enable gaze smoothing")]
        [SerializeField] internal VarjoEyeTracking.GazeOutputFilterType gazeOutputFilterType = VarjoEyeTracking.GazeOutputFilterType.None;
        public VarjoEyeTracking.GazeOutputFilterType GazeOutputFilterType => gazeOutputFilterType;

        [Tooltip("Specify which gaze output frequency to request from Varjo. Note that only VR-3, XR-3, XR-4 and Aero support 200Hz eye tracking.")]
        [SerializeField] internal VarjoEyeTracking.GazeOutputFrequency gazeOutputFrequency = VarjoEyeTracking.GazeOutputFrequency.MaximumSupported;
        public VarjoEyeTracking.GazeOutputFrequency GazeOutputFrequency => gazeOutputFrequency;

        /// <summary>
        /// Check whether the current target headset model supports hand tracking
        /// </summary>
        /// <returns></returns>
        internal bool IsHandTrackingSupported() {
            return targetHeadsetModel == VarjoHeadsetModel.VR3 || targetHeadsetModel == VarjoHeadsetModel.XR3;
        }

        internal bool IsOutputFrequencySupported() {
            return gazeOutputFrequency != VarjoEyeTracking.GazeOutputFrequency.Frequency200Hz || targetHeadsetModel == VarjoHeadsetModel.VR3 || targetHeadsetModel == VarjoHeadsetModel.XR3
                || targetHeadsetModel == VarjoHeadsetModel.XR4 || targetHeadsetModel == VarjoHeadsetModel.Aero;
        }

        private void Awake() {
            // only set up the instance in `Awake` in a build (during preloaded asset load)
            // in the Editor this is handled by the VarjoIntegrationSettingsManager
#if !UNITY_EDITOR
            _instance = this;
#endif
        }
    }
}

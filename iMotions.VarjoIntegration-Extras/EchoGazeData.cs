// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using UnityEngine;
using Varjo.XR;

namespace Three.VarjoIntegration {
    /// <summary>
    /// Helper component for debugging.
    /// </summary>
    public class EchoGazeData : MonoBehaviour {
        private void OnEnable() => VarjoGazeMonitor.Instance.OnGazeData += Echo;
        private void OnDisable() => VarjoGazeMonitor.Instance.OnGazeData -= Echo;
        private void Echo(VarjoEyeTracking.GazeData data) => Debug.Log(data.ToPrettyString());
    }
}
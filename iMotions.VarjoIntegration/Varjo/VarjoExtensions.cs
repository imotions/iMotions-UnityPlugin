// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System;
using System.Text;
using UnityEngine;
using Varjo.XR;

namespace Three.VarjoIntegration {
    /// <summary>
    /// Extension methods for Varjo data structures, mostly for converting to Unity data structures
    /// </summary>
    public static class VarjoExtensions {
        private static Vector3 FromThreeDoubles(double[] array) => (array == null || array.Length < 3) ? Vector3.zero : new Vector3((float)array[0], (float)array[1], (float)array[2]);

        /// <summary>
        /// Convert a <see cref="VarjoPlugin.GazeRay"/> struct, in the local coordinates of <paramref name="transform"/>, to a Unity ray
        /// </summary>
        /// <param name="gazeRay">Gaze ray, interpreted as local position and direction</param>
        /// <param name="transform"></param>
        /// <returns>A <see cref="Ray"/> in world coordinates</returns>
        public static Ray ToUnityRay(this VarjoEyeTracking.GazeRay gazeRay, Transform transform) => new Ray(transform.TransformPoint(gazeRay.origin), transform.TransformDirection(gazeRay.forward));

        /// <summary>
        /// Convert a <see cref="VarjoPlugin.GazeRay"/> struct, in world coordinates, to a Unity ray
        /// </summary>
        /// <param name="gazeRay">Gaze ray, interpreted as world position and direction</param>
        /// <returns>>A <see cref="Ray"/> in world coordinates</returns>
        public static Ray ToUnityRay(this VarjoEyeTracking.GazeRay gazeRay) => new Ray(gazeRay.origin, gazeRay.forward);

        public static Vector3 GetDirectionVector(this VarjoEyeTracking.GazeRay gazeRay) => gazeRay.forward;
        public static Vector3 GetPositionVector(this VarjoEyeTracking.GazeRay gazeRay) => gazeRay.origin;

        /// <summary>
        /// Construct a formatted string with most of the information in <paramref name="gazeData"/> for debugging purposes
        /// </summary>
        /// <param name="gazeData"></param>
        /// <param name="lineBreaks"></param>
        /// <returns></returns>
        public static string ToPrettyString(this VarjoEyeTracking.GazeData gazeData, bool lineBreaks = true) {
            var sb = new StringBuilder();
            Action<string> append = lineBreaks ? new Action<string>(s => sb.AppendLine(s)) : new Action<string>(s => sb.Append(s));
            append("GazeData {");
            append($"\t[Frame]             {gazeData.frameNumber}");
            append($"\t[CaptureTime]       {gazeData.captureTime}");
            append($"\t[CombinedStatus]    {gazeData.status}");
            append($"\t[CombinedDirection] {gazeData.gaze.GetDirectionVector()}");
            append($"\t[LeftStatus]        {gazeData.leftStatus}");
            append($"\t[LeftDirection]     {gazeData.left.GetDirectionVector()}");
            append($"\t[RightStatus]       {gazeData.rightStatus}");
            append($"\t[RightDirection]    {gazeData.right.GetDirectionVector()}");
            append("}");
            return sb.ToString();
        }
    }
}
// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System.Xml;
using UnityEngine;

namespace Three.VarjoIntegration.GazePoint {
    /// <summary>
    /// GazePoint "Eye Pupil" fields for a single eye.
    /// </summary>
    public readonly struct PupilOnCamera {
        /// <summary>
        /// Pupil position, as seen from the eye camera, in normalized camera coordinates [0.0, 1.0]. Corresponds to `{L,R}PC{X,Y}` records.
        /// </summary>
        public readonly Vector2 pupilPosition;

        /// <summary>
        /// Diameter of the pupil in pixels in the eye camera view. Corresponds to `{L,R}PD` records.
        /// </summary>
        public readonly float pupilDiameter;

        /// <summary>
        /// The scale factor of the right eye pupil (unitless).
        /// Value equals 1 at calibration depth, is less than 1 when user is closer to the eye tracker and greater than 1 when user is further away.
        /// </summary>
        public readonly float scaleFactor;

        /// <summary>
        /// Whether or not this record contains valid data. Corresponds to `{L,R}PV` records.
        /// </summary>
        public readonly bool isValid;

        public PupilOnCamera(Vector2 pupilPosition, float diameter, float scaleFactor, bool isValid) {
            this.pupilPosition = pupilPosition;
            pupilDiameter = diameter;
            this.scaleFactor = scaleFactor;
            this.isValid = isValid;
        }

        public PupilOnCamera(float x, float y, float diameter, float scaleFactor, bool isValid) : this(new Vector2(x, y), diameter, scaleFactor, isValid) { }

        /// <summary>
        /// Write this object's data into an XmlWriter as attributes of a GazePoint record.
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="prefix">"L" or "R"</param>
        public void ProvideXml(XmlWriter writer, string prefix) {
            writer.WriteAttributeString(prefix + "PCX", pupilPosition.x.ToString());
            writer.WriteAttributeString(prefix + "PCY", pupilPosition.y.ToString());
            writer.WriteAttributeString(prefix + "PD", pupilDiameter.ToString());
            writer.WriteAttributeString(prefix + "PS", scaleFactor.ToString());
            writer.WriteAttributeString(prefix + "PV", isValid ? "1" : "0");
        }

        public enum Eye { 
            Left,
            Right
        }

        public static PupilOnCamera MakeDummy(Eye eye, bool isValid) {
            var xValue = eye == Eye.Left ? 0.4f : 0.6f;
            return new PupilOnCamera(xValue, 0.5f, 10.45f, 1f, isValid);
        }
    }
}

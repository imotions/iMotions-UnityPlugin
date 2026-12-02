// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System.Xml;
using UnityEngine;

namespace Three.VarjoIntegration.GazePoint {
    /// <summary>
    /// GazePoint "Eye 3D Data" fields for a single eye.
    /// </summary>
    public readonly struct EyeLocation3D {
        public static PointOfGaze Invalid { get; } = new PointOfGaze(0, 0, false);

        /// <summary>
        /// 3D Eye position value in meters. Relative to camera focal point in the global frame. Corresponds to `{R,L}EYE{X,Y,Z}` record.
        /// </summary>
        public readonly Vector3 position;

        /// <summary>
        /// Pupil diameter in meters. Corresponds to `PUPILD` record.
        /// </summary>
        public readonly float pupilDiameter;

        /// <summary>
        /// Whether or not this record contains valid data. Corresponds to `PUPILV` record.
        /// </summary>
        public readonly bool isValid;

        public EyeLocation3D(Vector3 position, float pupilDiameter, bool isValid) {
            this.position = position;
            this.pupilDiameter = pupilDiameter;
            this.isValid = isValid;
        }

        public EyeLocation3D(float x, float y, float z, float pupilDiameter, bool isValid) : this(new Vector3(x, y, z), pupilDiameter, isValid) { }

        /// <summary>
        /// Write this object's data into an XmlWriter as attributes of a GazePoint record.
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="prefix">"L" or "R"</param>
        public void ProvideXml(XmlWriter writer, string prefix) {
            writer.WriteAttributeString(prefix + "EYEX", position.x.ToString());
            writer.WriteAttributeString(prefix + "EYEY", position.y.ToString());
            writer.WriteAttributeString(prefix + "EYEZ", position.z.ToString());
            writer.WriteAttributeString(prefix + "PUPILD", pupilDiameter.ToString());
            writer.WriteAttributeString(prefix + "PUPILV", isValid ? "1" : "0");
        }
        
        /// <summary>
        /// Dummy data used in iMotions Tobii integration.
        /// </summary>
        public static EyeLocation3D Dummy { get; } = new EyeLocation3D(
            -0.027770f,
            -0.004590f,
            0.63645f,
            0.00294f,
            true
        );

        public static EyeLocation3D DummyWithPupilSize(float size) => new EyeLocation3D(
            -0.027770f,
            -0.004590f,
            0.63645f,
            size,
            true
        );

    }
}

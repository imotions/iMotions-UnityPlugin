// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System.Xml;
using UnityEngine;

namespace Three.VarjoIntegration.GazePoint {
    /// <summary>
    /// GazePoint "Eye POG" fields for a single eye.
    /// </summary>
    public readonly struct PointOfGaze {
        public static PointOfGaze Invalid { get; } = new PointOfGaze(0, 0, false);

        /// <summary>
        /// Point of gaze position in normalized screen coordinates [0.0, 1.0]. Corresponds to `{L,R,B}POG{X,Y}` records.
        /// </summary>
        public readonly Vector2 position;

        /// <summary>
        /// Whether or not this record contains valid data. Corresponds to `{L,R,B}POGV` record.
        /// </summary>
        public readonly bool isValid;

        public PointOfGaze(Vector2 position, bool isValid) {
            this.position = position;
            this.isValid = isValid;
        }

        public PointOfGaze(float x, float y, bool isValid) : this(new Vector2(x, y), isValid) { }
        
        /// <summary>
        /// Write this object's data into an XmlWriter as attributes of a GazePoint record.
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="prefix">"B", "L" or "R"</param>
        public void ProvideXml(XmlWriter writer, string prefix) {
            writer.WriteAttributeString(prefix + "POGX", position.x.ToString());
            writer.WriteAttributeString(prefix + "POGY", position.y.ToString());
            writer.WriteAttributeString(prefix + "POGV", isValid ? "1" : "0");
        }
    }
}

// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System.Xml;
using UnityEngine;

namespace Three.VarjoIntegration.GazePoint {
    /// <summary>
    /// GazePoint "Fixation POG" fields.
    /// This class is included for completeness but not currently used in the iMotions / Varjo integration.
    /// </summary>
    public readonly struct FixationPointOfGaze {
        /// <summary>
        /// Point of Gaze screen coordinates in normalized screen coordinates [0.0, 1.0]. Corresponds to `FPOG{X,Y}` records.
        /// </summary>
        public readonly Vector2 position;

        /// <summary>
        /// Duration of fixation in seconds. Corresponds to `FPOGD` record.
        /// </summary>
        public readonly float duration;

        /// <summary>
        /// Point of Gaze ID number. Corresponds to `FPOGID` records.
        /// </summary>
        public readonly int id;

        /// <summary>
        /// Whether or not this PoG contains valid data. Corresponds to `FPOGV` record.
        /// </summary>
        public readonly bool isValid;

        public FixationPointOfGaze(Vector2 position, float duration, int id, bool isValid) {
            this.position = position;
            this.duration = duration;
            this.id = id;
            this.isValid = isValid;
        }

        public FixationPointOfGaze(float x, float y, float duration, int id, bool isValid) : this(new Vector2(x, y), duration, id, isValid) { }

        /// <summary>
        /// Write this object's data into an XmlWriter as attributes of a GazePoint record.
        /// </summary>
        /// <param name="writer"></param>
        public void ProvideXml(XmlWriter writer) {
            writer.WriteAttributeString("FPOGX", position.x.ToString());
            writer.WriteAttributeString("FPOGY", position.y.ToString());
            writer.WriteAttributeString("FPOGD", duration.ToString());
            writer.WriteAttributeString("FPOGID", id.ToString());
            writer.WriteAttributeString("FPOGV", isValid ? "1" : "0");
        }
    }
}

// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System.Xml;
using UnityEngine;

namespace Three.VarjoIntegration.GazePoint {

    /// <summary>
    /// GazePoint "Cursor position" fields.
    /// This class is included for completeness but not currently used in the iMotions / Varjo integration.
    /// </summary>
    public readonly struct CursorPosition {
        /// <summary>
        /// Cursor position with X and Y values in normalized screen coordinates [0.0, 1.0]
        /// </summary>
        public readonly Vector2 position;

        /// <summary>
        /// Mouse input state.
        /// </summary>
        public readonly GazePointMouseCursorState state;

        public CursorPosition(Vector2 position, GazePointMouseCursorState state) {
            this.position = position;
            this.state = state;
        }

        /// <summary>
        /// Write this object's data into an XmlWriter as attributes of a GazePoint record.
        /// </summary>
        /// <param name="writer"></param>
        public void ProvideXml(XmlWriter writer) {
            writer.WriteAttributeString("CX", position.x.ToString());
            writer.WriteAttributeString("CY", position.y.ToString());
            writer.WriteAttributeString("CS", state.ToString());
        }
    }
}

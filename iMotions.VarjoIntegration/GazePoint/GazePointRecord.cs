// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System;
using System.Xml;
using UnityEngine;

namespace Three.VarjoIntegration.GazePoint {
    /// <summary>
    /// A GazePoint data record per the Open Gaze API v2.0.
    /// </summary>
    public class GazePointRecord {
        public int Counter { get; set; } = 0;
        public float Time { get; set; } // seconds
        public long? TimeTick { get; set; }
        public FixationPointOfGaze? FixPoG { get; set; }
        public PointOfGaze? LeftPOG { get; set; }
        public PointOfGaze? RightPOG { get; set; }
        public PointOfGaze? BestPOG { get; set; }
        public PupilOnCamera? LeftPupil { get; set; }
        public PupilOnCamera? RightPupil { get; set; }
        public EyeLocation3D? LeftEyeLocation { get; set; }
        public EyeLocation3D? RightEyeLocation { get; set; }
        public CursorPosition? Cursor { get; set; }
        public string UserData { get; set; }

        public GazePointRecord() { }

        /// <summary>
        /// Write this data record into an XmlWriter as an XML element compliant with the GazePoint specifications.
        /// </summary>
        /// <param name="writer"></param>
        public void ProvideXml(XmlWriter writer) {
            writer.WriteStartElement("REC");
            writer.WriteAttributeString("CNT", Counter.ToString());
            writer.WriteAttributeString("TIME", Time.ToString());

            if (TimeTick.HasValue) writer.WriteAttributeString("TIME_TICK", TimeTick.Value.ToString());

            FixPoG?.ProvideXml(writer);

            LeftPOG?.ProvideXml(writer,"L");
            RightPOG?.ProvideXml(writer,"R");
            BestPOG?.ProvideXml(writer,"B");

            LeftPupil?.ProvideXml(writer,"L");
            RightPupil?.ProvideXml(writer,"R");

            LeftEyeLocation?.ProvideXml(writer, "L");
            RightEyeLocation?.ProvideXml(writer, "R");

            Cursor?.ProvideXml(writer);

            if (!string.IsNullOrEmpty(UserData)) writer.WriteAttributeString("USER", UserData);

            writer.WriteEndElement();
        }
    }
}

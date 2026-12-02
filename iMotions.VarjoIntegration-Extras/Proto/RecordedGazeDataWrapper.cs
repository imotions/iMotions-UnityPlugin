// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using ProtoBuf;
using System;
using Varjo.XR;

namespace Three.VarjoIntegration.Testing {
    /// <summary>
    /// Protobuf object to associate a <see cref="RecordedGazeData"/> object with a <see cref="TimeSpan"/> indicating when it was recorded relative to the start of a recording session.
    /// </summary>
    [ProtoContract(ImplicitFields = ImplicitFields.AllFields)]
    public class RecordedGazeDataWrapper : BaseRecordingMessage {
        public RecordedGazeData Data { get; set; }

        public RecordedGazeDataWrapper() : base() { }

        public RecordedGazeDataWrapper(RecordedGazeData data) : base() {
            Data = data;
        }

        public RecordedGazeDataWrapper(VarjoEyeTracking.GazeData data)
            : this(new RecordedGazeData(data)) { }
    }
}
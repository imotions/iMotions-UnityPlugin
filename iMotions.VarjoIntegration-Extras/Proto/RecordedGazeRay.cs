// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using ProtoBuf;
using System.Linq;
using UnityEngine;
using Varjo.XR;

namespace Three.VarjoIntegration.Testing {
    /// <summary>
    /// Protobuf object that acts as a one-to-one mapping of the <see cref="VarjoPlugin.GazeRay"/> struct.
    /// </summary>
    [ProtoContract]
    public class RecordedGazeRay {
        [ProtoMember(1)] public Vector3 Origin { get; set; }
        [ProtoMember(2)] public Vector3 Forward { get; set; }

        public RecordedGazeRay() { }

        public RecordedGazeRay(VarjoEyeTracking.GazeRay src) {
            // ToArray() is used to clone
            Origin = src.origin;
            Forward = src.forward;
        }

        public VarjoEyeTracking.GazeRay ToSourceFormat() => new VarjoEyeTracking.GazeRay {
            origin = Origin,
            forward = Forward,
        };
    }
}
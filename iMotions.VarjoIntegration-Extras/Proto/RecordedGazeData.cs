// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using ProtoBuf;
using Varjo.XR;

namespace Three.VarjoIntegration.Testing {
    /// <summary>
    /// Protobuf object that acts as a one-to-one mapping of the <see cref="VarjoPlugin.GazeData"/> struct.
    /// </summary>
    [ProtoContract]
    public class RecordedGazeData {
        [ProtoMember(1)] public RecordedGazeRay Left { get; set; }
        [ProtoMember(2)] public RecordedGazeRay Right { get; set; }
        [ProtoMember(3)] public RecordedGazeRay Gaze { get; set; }
        [ProtoMember(4)] public float FocusDistance { get; set; }
        [ProtoMember(5)] public float FocusStability { get; set; }
        [ProtoMember(6)] public long CaptureTime { get; set; }
        [ProtoMember(7)] public  VarjoEyeTracking.GazeEyeStatus LeftStatus { get; set; }
        [ProtoMember(8)] public VarjoEyeTracking.GazeEyeStatus RightStatus { get; set; }
        [ProtoMember(9)] public VarjoEyeTracking.GazeStatus Status { get; set; }
        [ProtoMember(10)] public long FrameNumber { get; set; }
        [ProtoMember(11)] public float LeftPupilSize { get; set; }
        [ProtoMember(12)] public float RightPupilSize { get; set; }

        public RecordedGazeData() { }

        public RecordedGazeData(VarjoEyeTracking.GazeData src) {
            Left = new RecordedGazeRay(src.left);
            Right = new RecordedGazeRay(src.right);
            Gaze = new RecordedGazeRay(src.gaze);
            FocusDistance = src.focusDistance;
            FocusStability = src.focusStability;
            CaptureTime = src.captureTime;
            LeftStatus = src.leftStatus;
            RightStatus = src.rightStatus;
            Status = src.status;
            FrameNumber = src.frameNumber;
            LeftPupilSize = src.leftPupilSize;
            RightPupilSize = src.rightPupilSize;
        }

        public VarjoEyeTracking.GazeData ToSourceFormat() => new VarjoEyeTracking.GazeData {
            left = Left?.ToSourceFormat() ?? default(VarjoEyeTracking.GazeRay),
            right = Right?.ToSourceFormat() ?? default(VarjoEyeTracking.GazeRay),
            gaze = Gaze?.ToSourceFormat() ?? default(VarjoEyeTracking.GazeRay),
            focusDistance = FocusDistance,
            focusStability = FocusStability,
            captureTime = CaptureTime,
            leftStatus = LeftStatus,
            rightStatus = RightStatus,
            status = Status,
            frameNumber = FrameNumber,
            leftPupilSize = LeftPupilSize,
            rightPupilSize = RightPupilSize
        };
    }
}
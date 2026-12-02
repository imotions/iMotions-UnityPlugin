using ProtoBuf;
using System;
using System.Text;
using UnityEngine;

namespace Three.VarjoIntegration.Testing {
    [ProtoContract(ImplicitFields = ImplicitFields.AllFields)]
    public class LocalPoseMessage : BaseRecordingMessage {
        public Pose LocalPose { get; set; }

        public LocalPoseMessage() : base() { }
        public LocalPoseMessage(Pose pose) : base() {
            this.LocalPose = pose;
        }

        public override string ToString() {
            var sb = new StringBuilder();
            sb.Append('[');
            sb.Append(RecordTimeTicks);
            sb.Append("] ");
            sb.Append(DataSourceID);
            sb.Append(": (pose = ");
            sb.Append(LocalPose);
            sb.Append(')');
            return sb.ToString();
        }
    }
}

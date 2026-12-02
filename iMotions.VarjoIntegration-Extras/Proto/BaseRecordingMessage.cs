using ProtoBuf;
using System;

namespace Three.VarjoIntegration.Testing {
    [ProtoContract(ImplicitFields = ImplicitFields.AllFields)]
    [ProtoInclude((int)RecordingMessageType.RecordedGazeDataWrapper, typeof(RecordedGazeDataWrapper))]
    [ProtoInclude((int)RecordingMessageType.LocalPoseMessage, typeof(LocalPoseMessage))]
    public abstract class BaseRecordingMessage {
        public string DataSourceID { get; set; }
        public long RecordTimeTicks { get; set; }

        protected BaseRecordingMessage() { }

        public TimeSpan GetRecordTime() => TimeSpan.FromTicks(RecordTimeTicks);
    }
}

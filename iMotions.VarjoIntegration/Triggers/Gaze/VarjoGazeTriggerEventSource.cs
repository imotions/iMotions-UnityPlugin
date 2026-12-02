using System;

using Three.iMotions.ExternalEvents;
using Three.iMotions.Triggers;
using UnityEngine;
using Varjo.XR;

namespace Three.VarjoIntegration.Triggers {
    [DisallowMultipleComponent]
    public class VarjoGazeTriggerEventSource : BaseExternalEventSource<DiscreteMarkerDTO> {
        private static string _MakeTriggerName(string triggerName, bool isExit = false) => string.Concat("GAZE:", (isExit ? "EXIT:" : "ENTER:"), triggerName);

        private const int MAX_HITS = 16;

        [Tooltip("Required. Reference to the head point of view mapper.")]
        [SerializeField] private Transform headTransform;

        [Tooltip("Layer mask to use to filter GazeTrigger targets.")]
        [SerializeField] private LayerMask gazeTriggerLayerMask = -1;

        public override event Action<DiscreteMarkerDTO> OnExternalEvent;

        private readonly RaycastHit[] _tmpHits = new RaycastHit[MAX_HITS];
        private VarjoGazeTrigger _lastTrigger;

        private void FixedUpdate() {
            var gazeData = VarjoGazeMonitor.Instance.GetCurrentGaze();
            // if either eye has invalid data, skip
            if (gazeData.leftStatus == VarjoEyeTracking.GazeEyeStatus.Invalid
                || gazeData.rightStatus == VarjoEyeTracking.GazeEyeStatus.Invalid
            ) return;

            var ray = new Ray(
                headTransform.TransformPoint(gazeData.gaze.origin),
                headTransform.TransformDirection(gazeData.gaze.forward));

            var raycastHits = Physics.RaycastNonAlloc(ray, _tmpHits, float.MaxValue, gazeTriggerLayerMask);
            if (raycastHits == 0) _UpdateLatestTrigger(null);

            float closestTriggerToFocalPointDistance = float.MaxValue;
            float closestTriggerDistance = float.MaxValue;
            VarjoGazeTrigger closestTrigger = null, closestTriggerToFocalPoint = null;
            for (var i = 0; i < raycastHits; ++i) {
                var gazeTrigger = _tmpHits[i].collider.GetComponent<VarjoGazeTrigger>();
                if (gazeTrigger == null) continue;

                var distance = _tmpHits[i].distance;
                var distanceToFocalPoint = Mathf.Abs(distance - gazeData.focusDistance);

                if (distance < closestTriggerDistance) {
                    closestTrigger = gazeTrigger;
                    closestTriggerDistance = distance;
                }

                if (distanceToFocalPoint < closestTriggerToFocalPointDistance) {
                    closestTriggerToFocalPoint = gazeTrigger;
                    closestTriggerToFocalPointDistance = distance;
                }
            }

            if (closestTrigger == null && closestTriggerToFocalPoint == null) {
                _UpdateLatestTrigger(null);
            } else if (closestTrigger == closestTriggerToFocalPoint || gazeData.focusDistance > 1.9999f) {
                // Varjo will set focus distance to 2 meters for parallel or diverging vectors, so
                // in this case, or if both triggers are the same, then we prioritize the closest trigger
                _UpdateLatestTrigger(closestTrigger);
            } else {
                // otherwise we think focal point might be more meaningful, so we use the trigger we found that was closest to the focal point
                _UpdateLatestTrigger(closestTriggerToFocalPoint);
            }
        }

        private void _UpdateLatestTrigger(VarjoGazeTrigger trigger) {
            if (trigger == _lastTrigger) return;

            if (_lastTrigger != null) {
                OnExternalEvent?.Invoke(
                    new DiscreteMarkerDTO(_MakeTriggerName(_lastTrigger.TriggerName, isExit: true),
                        markerType: MarkerType.DiscreteMarker));
            }

            _lastTrigger = trigger;

            if (trigger != null) {
                OnExternalEvent?.Invoke(
                    new DiscreteMarkerDTO(_MakeTriggerName(trigger.TriggerName, isExit: false),
                        markerType: MarkerType.DiscreteMarker));
            }
        }

        private void Reset() {
            headTransform = transform;
        }
    }
}

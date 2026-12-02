using System.Collections.Generic;

using UnityEngine;

using Three.VarjoIntegration.Settings;

#if THREE_USE_HAND_TRACKING
using Leap.Unity;
#endif

#if UNITY_EDITOR
using UnityEditor;
#if UNITY_2021_2_OR_NEWER
using PrefabStageUtility = UnityEditor.SceneManagement.PrefabStageUtility;
#else
using PrefabStageUtility = UnityEditor.Experimental.SceneManagement.PrefabStageUtility;
#endif

#endif

namespace Three.VarjoIntegration.Varjo {
    using Pose = UnityEngine.Pose;

    /// <summary>
    /// Manage hand tracking for Varjo. This component primarily ensures that the <see cref="LeapXRServiceProvider"/>'s hand tracking offset
    /// is set up correctly for exact hand mapping on Varjo headsets.
    /// </summary>
#if THREE_USE_HAND_TRACKING
    [RequireComponent(typeof(LeapXRServiceProvider))]
#endif
    [ExecuteAlways]
    public sealed class VarjoHandTracking : MonoBehaviour {
        private readonly static Dictionary<VarjoHeadsetModel, Pose> _handTrackingOffsets = new Dictionary<VarjoHeadsetModel, Pose> {
            // VR-2 Pro hand tracking offset
            /*{ VarjoHeadsetModel.VR2Pro, new Pose(new Vector3(0f, -0.025734f, 0.068423f), Quaternion.AngleAxis(5f, Vector3.right)) },*/

            // XR/VR-3 hand tracking offset
            { VarjoHeadsetModel.VR3, new Pose(new Vector3(0f, -0.0112f, 0.0999f), Quaternion.identity) },
            { VarjoHeadsetModel.XR3, new Pose(new Vector3(0f, -0.0112f, 0.0999f), Quaternion.identity) },
        };

        [SerializeField, HideInInspector] private Transform _handTrackingOffset;
        [SerializeField, HideInInspector] private VarjoHeadsetModel _targetHeadset;

#if UNITY_EDITOR
        private void Awake() {
            if (!Application.isPlaying && PrefabStageUtility.GetCurrentPrefabStage() == null) {
                // subscribe to editor hierarchy change events
                EditorApplication.hierarchyChanged += _RefreshOffsetIfNeeded;
                // refresh once on awake
                _RefreshOffsetIfNeeded();
            }
        }

        private void Update() {
            if (PrefabStageUtility.GetCurrentPrefabStage() == null) {
                // check mainly for value changes to the hand tracking offset to force them
                _RefreshOffsetIfNeeded();
            }
        }

        private void OnDestroy() {
            if (!Application.isPlaying) {
                if (_handTrackingOffset != null) DestroyImmediate(_handTrackingOffset.gameObject);
                EditorApplication.hierarchyChanged -= _RefreshOffsetIfNeeded;
            }
        }

        private void _RefreshOffsetIfNeeded() {
            var targetHeadset = VarjoIntegrationSettings.Instance.targetHeadsetModel;

            // if it's been destroyed, and we should have one, create it
            if (_handTrackingOffset == null) {
                if (_handTrackingOffsets.ContainsKey(targetHeadset)) _FindOrCreateOffset(targetHeadset);
            }
            // if it's been reparented, steal it back
            else if (_handTrackingOffset.parent != transform) _ReapplyOffset(targetHeadset);
            else if (_handTrackingOffset.hasChanged) {
                // if the transform has otherwise been edited, reset the offset
                _handTrackingOffset.hasChanged = false;
                _ReapplyOffset(targetHeadset);
            } else if (targetHeadset != _targetHeadset) {
                if (_handTrackingOffsets.ContainsKey(targetHeadset)) {
                    _targetHeadset = targetHeadset;
                    // if the target headset has changed, reapply the offset and reset the name
                    _handTrackingOffset.gameObject.name = _GetName(targetHeadset);
                    _ReapplyOffset(targetHeadset);
                } else {
                    // destroy the child
                    DestroyImmediate(_handTrackingOffset.gameObject);
                    _handTrackingOffset = null;
                }
            }
        }

        private void _ReapplyOffset(VarjoHeadsetModel activeModel) {
            var target = _handTrackingOffset;
            target.SetParent(transform, false);
            var localPose = _handTrackingOffsets[activeModel];
            target.localPosition = localPose.position;
            target.localRotation = localPose.rotation;
        }

        private void _FindOrCreateOffset(VarjoHeadsetModel activeModel) {
            var targetName = _GetName(activeModel);
            for (var i = 0; i < transform.childCount; ++i) {
                var child = transform.GetChild(i);
                if (child.name == _GetName(activeModel)) {
                    _handTrackingOffset = child;
                }
            }

            if (_handTrackingOffset == null) {
                var go = new GameObject(targetName);
                _handTrackingOffset = go.transform;
            }

            _ReapplyOffset(activeModel);

#if THREE_USE_HAND_TRACKING
            var serviceProvider = GetComponent<LeapXRServiceProvider>();
            // setup the service provider offset
            serviceProvider.deviceOrigin = _handTrackingOffset;
            serviceProvider.deviceOffsetMode = LeapXRServiceProvider.DeviceOffsetMode.Transform;
#endif
        }

        private string _GetName(VarjoHeadsetModel model) => $"Varjo {model} Hand Tracking Offset";
#endif
    }
}

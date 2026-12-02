using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Three.VarjoIntegration.Varjo;
using UnityEditor;
#if UNITY_2021_2_OR_NEWER
using PrefabStageUtility = UnityEditor.SceneManagement.PrefabStageUtility;
#else
using PrefabStageUtility = UnityEditor.Experimental.SceneManagement.PrefabStageUtility;
#endif


namespace Three.VarjoIntegration.Editor {
    [CustomEditor(typeof(VarjoHandTracking))]
    internal class VarjoHandTrackingEditor : UnityEditor.Editor {
        public override void OnInspectorGUI() {
            base.OnInspectorGUI();

            var settings = VarjoIntegrationSettingsManager.settings;
            if (!settings.IsHandTrackingSupported())
                EditorGUILayout.HelpBox($"The current target headset '{settings.TargetHeadset}' does not support hand tracking", MessageType.Error);
            else if (!settings.IsHandTrackingEnabled)
                EditorGUILayout.HelpBox("Hand tracking is not enabled in the integration settings. Please enable hand tracking to use the VarjoHandTracking component.", MessageType.Warning);
            else if (PrefabStageUtility.GetCurrentPrefabStage() != null) {
                EditorGUILayout.HelpBox("This component will only update the UltraLeap hand tracking offset in a scene, not in prefab mode.", MessageType.Info);
            }
        }
    }
}

using UnityEditor;
using UnityEngine;
using Wagenheimer.CloudSave.UI;

namespace Wagenheimer.CloudSave.Editor.UI
{
    public static class CloudSaveDebugOverlayEditor
    {
        [MenuItem("Tools/Wagenheimer/Cloud Save/Add Cloud Save Debug Overlay to Scene", priority = 36)]
        public static void AddDebugOverlayToScene()
        {
#if !WAGENHEIMER_DEBUGKIT
            Debug.LogWarning("[CloudSave] The debug overlay stays inactive until com.wagenheimer.debugkit is installed " +
                             "(https://github.com/wagenheimer/UnityDebugKit.git#v1.0.0).");
#endif
            var existing = Object.FindFirstObjectByType<CloudSaveDebugOverlay>();
            if (existing != null)
            {
                Selection.activeGameObject = existing.gameObject;
                EditorGUIUtility.PingObject(existing.gameObject);
                Debug.Log("[CloudSave] CloudSaveDebugOverlay already exists in the current scene.");
                return;
            }

            var go = new GameObject("[CloudSaveDebugOverlay]");
            go.AddComponent<CloudSaveDebugOverlay>();
            Undo.RegisterCreatedObjectUndo(go, "Create Cloud Save Debug Overlay");
            Selection.activeGameObject = go;
            Debug.Log("[CloudSave] Added CloudSaveDebugOverlay to active scene.");
        }
    }
}

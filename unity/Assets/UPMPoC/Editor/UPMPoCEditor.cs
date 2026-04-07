using UnityEditor;
using UnityEngine;

namespace UPMPoC.Editor
{
    public class UPMPoCEditor : EditorWindow
    {
        [MenuItem("UPMPoC/Settings")]
        public static void ShowWindow()
        {
            GetWindow<UPMPoCEditor>("UPMPoC Settings");
        }

        void OnGUI()
        {
            GUILayout.Label("UPMPoC Settings", EditorStyles.boldLabel);
            GUILayout.Label("This is a PoC project for Unity Plugin / UPM integration.");
        }
    }
}

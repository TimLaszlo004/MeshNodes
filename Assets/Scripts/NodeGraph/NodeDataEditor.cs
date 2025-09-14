#if UNITY_EDITOR
using UnityEngine;
using System.IO;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Callbacks;

namespace MeshNodes
{
    [CustomEditor(typeof(NodeObject))]
    public class NodeObjectEditorView : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            NodeObject nodeObject = (NodeObject)target;
            if (GUILayout.Button("Open"))
            {
				ShowGraphEditWindow(AssetDatabase.GetAssetPath(nodeObject), nodeObject);
            }
            DrawDefaultInspector();
        }


        private static bool ShowGraphEditWindow(string path, NodeObject nodeObject)
		{
			var guid = AssetDatabase.AssetPathToGUID(path);
			var extension = Path.GetExtension(path);

			var foundWindow = false;
			foreach (var w in Resources.FindObjectsOfTypeAll<NodeEditorWindow>())
			{
				if (w.SelectedGuid == guid)
				{
					foundWindow = true;
					w.Focus();
				}
			}

			if (!foundWindow)
			{
				var window = EditorWindow.CreateWindow<NodeEditorWindow>(typeof(NodeEditorWindow), typeof(SceneView));
				window.Initialize(guid, nodeObject);
			}

			return true;
		}
    }
}
#endif

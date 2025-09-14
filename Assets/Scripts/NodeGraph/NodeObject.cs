using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
#if UNITY_EDITOR
using UnityEditor.Callbacks;
using UnityEditor;
#endif

namespace MeshNodes
{
	[CreateAssetMenu(fileName = "New MeshGraph", menuName = "MeshGraph")]
	public class NodeObject : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private NodeData nodeGraphData_ = new NodeData();

		public event Action Deserialized;

		public NodeData GraphData
		{
			get { return nodeGraphData_; }
		}

		public void Initialize(NodeData nodeGraphData)
		{
			nodeGraphData_ = nodeGraphData;
			if (nodeGraphData_ == null)
			{
				nodeGraphData_ = new NodeData();
			}
		}

		public void RegisterCompleteObjectUndo(string name)
		{
#if UNITY_EDITOR
			UnityEditor.Undo.RegisterCompleteObjectUndo(this, name);
#endif
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			// if (Deserialized != null) Deserialized();
			Deserialized?.Invoke();
		}

#if UNITY_EDITOR
		[OnOpenAsset]
        public static bool OnOpenAsset(int instanceId, int line)
        {
            var graphWindow = EditorUtility.InstanceIDToObject(instanceId) as NodeObject;
            var path = AssetDatabase.GetAssetPath(graphWindow);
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
				window.Initialize(guid, graphWindow);
			}

			return true;
        }
#endif
	}
}

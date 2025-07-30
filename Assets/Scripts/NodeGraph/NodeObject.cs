using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MeshNodes
{
	[CreateAssetMenu(fileName = "New MeshGraph", menuName = "MeshGraph")]
	public class NodeObject : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private NodeData nodeGraphData_;
		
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
			if (Deserialized != null) Deserialized();
		}
	}
}

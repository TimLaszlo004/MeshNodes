using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MeshNodes
{
	[Serializable]
	public class NodeData 
	{		
		[SerializeField]
		private List<SerializedNode> serializedNodes_ = new List<SerializedNode>();
		
		[SerializeField]
		private List<SerializedEdge> serializedEdges_ = new List<SerializedEdge>();
		
		public List<SerializedEdge> SerializedEdges
		{
			get { return serializedEdges_; }
		}

		public List<SerializedNode> SerializedNodes
		{
			get { return serializedNodes_; }
		}
	}

	[Serializable]
	public class SerializedNode
	{
		public NodeType NodeType;
		public string NodeGuid;
		public Vector2 NodePosition;
	}
	
	[Serializable]
	public class SerializedEdge
	{
		public string SourceNodeGuid;
		public int SourceMemberID;
		public string TargetNodeGuid;
		public int TargetMemberID;
	}
}
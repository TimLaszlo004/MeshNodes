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


		[SerializeField]
		private List<PortEntry> inputPorts_ = new List<PortEntry>();

		public List<SerializedEdge> SerializedEdges
		{
			get { return serializedEdges_; }
		}

		public List<SerializedNode> SerializedNodes
		{
			get { return serializedNodes_; }
		}

		public List<PortEntry> InputPorts
		{
			get { return inputPorts_; }
			set { inputPorts_ = value; }
		}

		public void SetInputPortName(int id, string name)
		{
			if (id < 0 || id >= inputPorts_.Count)
			{
				Debug.LogWarning($"Input port ID {id} is out of range (0-{inputPorts_.Count}). Cannot set name to '{name}'.");
				return;
			}
			inputPorts_[id].Name = name;
		}
	}

	[Serializable]
	public class PortEntry
	{
		public string Name;
		public PortType Type;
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
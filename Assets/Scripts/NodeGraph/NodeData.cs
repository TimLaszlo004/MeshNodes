using System;
using System.Collections;
using System.Collections.Generic;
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

		// [SerializeField]
		// private List<PortEntry> staticInputPorts_ = new List<PortEntry>();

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

		public NodeData Clone()
		{
			var clone = new NodeData();
			clone.serializedNodes_ = new List<SerializedNode>(serializedNodes_);
			clone.serializedEdges_ = new List<SerializedEdge>(serializedEdges_);
			clone.inputPorts_ = new List<PortEntry>(inputPorts_);
			return clone;
		}

	}

	[Serializable]
	public class PortEntry
	{
		[SerializeField] public string Name;
		[SerializeField] public PortType Type;

		public bool EqualsTo(PortEntry other)
		{
			if (other == null) return false;
			return Name == other.Name && Type == other.Type;
		}

		public string print(){
			return $"PortEntry(Name: {Name}, Type: {Type})";
		}
	}

	[Serializable]
	public class SerializedNode
	{
		[SerializeField] public NodeType NodeType;
		[SerializeField] public string NodeGuid;
		[SerializeField] public Vector2 NodePosition;

		public bool EqualsTo(SerializedNode other)
		{
			if (other == null) return false;
			return NodeType == other.NodeType && NodeGuid == other.NodeGuid && NodePosition == other.NodePosition;
		}

		public string print(){
			return $"SerializedNode(NodeType: {NodeType}, NodeGuid: {NodeGuid}, NodePosition: {NodePosition})";
		}
	}

	[Serializable]
	public class SerializedEdge
	{
		[SerializeField] public string SourceNodeGuid;
		[SerializeField] public int SourceMemberID;
		[SerializeField] public string TargetNodeGuid;
		[SerializeField] public int TargetMemberID;

		public bool EqualsTo(SerializedEdge other)
		{
			if (other == null) return false;
			return SourceNodeGuid == other.SourceNodeGuid && SourceMemberID == other.SourceMemberID && TargetNodeGuid == other.TargetNodeGuid && TargetMemberID == other.TargetMemberID;
		}

		public string print(){
			return $"SerializedEdge(SourceNodeGuid: {SourceNodeGuid}, SourceMemberID: {SourceMemberID}, TargetNodeGuid: {TargetNodeGuid}, TargetMemberID: {TargetMemberID})";
		}
	}

	[Serializable]
	public class SerializedBreakpoint
	{
	    [SerializeField] public SerializedEdge Edge;
		[SerializeField] public Vector2 Position;
		[SerializeField] public string Message;

		public bool EqualsTo(SerializedBreakpoint other)
		{
			if (other == null) return false;
			return Edge.EqualsTo(other.Edge) && Position == other.Position && Message == other.Message;
		}

		public string print(){
			return $"SerializedBreakpoint(Edge: {Edge.print()}, Position: {Position}, Message: {Message})";
		}
	}
}

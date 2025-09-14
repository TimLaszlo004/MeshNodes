#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.Experimental.UIElements.GraphView;
using UnityEditor.Experimental.GraphView;

namespace MeshNodes
{
    public class NodeView : Node
    {
        [SerializeField]
        private string GUID;
        [SerializeField]
        private Vector2 position_;
        [SerializeField]
        private NodeType type_;

        public Vector2 position => position_;
        public NodeType type => type_;
        public string guid => GUID;

        public NodeView(NodeType type)
        {
            this.type_ = type;
            GUID = System.Guid.NewGuid().ToString();
            position_ = new Vector2(0, 0);
            title = StaticNodeData.GetNodeDisplayName(StaticNodeData.GetNodeAttributes(type));
        }

        public NodeView(SerializedNode data)
        {
            this.type_ = data.NodeType;
            this.GUID = data.NodeGuid;
            this.position_ = data.NodePosition;
            title = StaticNodeData.GetNodeDisplayName(StaticNodeData.GetNodeAttributes(type));
        }
    }
}
#endif

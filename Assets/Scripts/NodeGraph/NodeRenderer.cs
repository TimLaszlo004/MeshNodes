using UnityEngine;
using System.Collections.Generic;

namespace MeshNodes
{
    [System.Serializable]
    public enum RenderType
    {
        MeshObject,
        Awake,
        Start,
        Update,
        FixedUpdate
    }

    public class RenderGraphElement
    {
        public bool Unfolded = false;
        public bool IsCached = false;
        public List<object> CachedValue = new List<object>();
        public SerializedNode SerializedNode;
        public List<RenderGraphElement> Children = new List<RenderGraphElement>();
        public RenderGraphElement Parent = null;
    }

    public class NodeRenderer : MonoBehaviour
    {
        [SerializeField]
        NodeObject nodeObject;

        [SerializeField]
        List<object> inputVariables = new List<object>();

        [SerializeField]
        RenderType renderType = RenderType.Awake;

        void Awake()
        {
            if (renderType == RenderType.Awake)
            {
                RunGraph();
            }
            
        }

        void Start()
        {
            if (renderType == RenderType.Start)
            {
                RunGraph();
            }
        }

        void Update()
        {
            if (renderType == RenderType.Update)
            {
                RunGraph();
            }
        }

        void FixedUpdate()
        {
            if (renderType == RenderType.FixedUpdate)
            {
                RunGraph();
            }
        }
       

        void RunGraph(){
            // find output nodes
            NodeData nodeData = nodeObject.GraphData;
            RenderGraphElement rootElement = new RenderGraphElement();
            foreach (var nd in nodeData.SerializedNodes)
            {
                // Debug.Log($"Found node: {nd.NodeGuid} of type {StaticNodeData.GetNodeAttributes(nd.NodeType).name}");
                if (nd.NodeType == NodeType.OutputNode)
                {
                    Debug.Log($"Found output node: {nd.NodeGuid}");
                    var childElement = new RenderGraphElement { SerializedNode = nd, Parent = rootElement };
                    rootElement.Children.Add(childElement);
                    UnfoldElement(childElement, nodeData);
                }
            }

            // Debug.Log(rootElement.Children[0].Children.Count + " output nodes found.");

            // trace connections and build tree

            // for () {

            // }
            // gather input variables and pass them to input nodes as output
            // run calculate functions on graph
        }

        List<SerializedNode> processedNodes = new List<SerializedNode>();

        void UnfoldElement(RenderGraphElement rootElement, NodeData graphData)
        {
            if (rootElement == null || graphData == null)
                return;

            processedNodes.Add(rootElement.SerializedNode);
            // find children and unfold them
            foreach (var edge in graphData.SerializedEdges)
            {
                // Debug.Log($"Found edge: {edge.SourceNodeGuid} -> {edge.TargetNodeGuid}");
                if (edge.SourceNodeGuid == rootElement.SerializedNode.NodeGuid)
                {
                    var childElement = new RenderGraphElement { SerializedNode = GetNodeByGuid(edge.TargetNodeGuid, graphData) };
                    //TODO: check if it is already a child or not
                    bool skip = false;
                    foreach (var processedNode in processedNodes)
                    {
                        if (StaticNodeData.IsSameNode(processedNode, childElement.SerializedNode))
                        {
                            Debug.LogWarning($"WARNING: Loop detected in the graph for node {StaticNodeData.GetNodeAttributes(childElement.SerializedNode.NodeType).name} with guid {childElement.SerializedNode.NodeGuid}. Skipping to prevent infinite loop.");
                            skip = true;
                            break;
                        }
                    }

                    if (skip) continue;

                    rootElement.Children.Add(childElement);
                    if (rootElement.SerializedNode != null) {
                        Debug.Log($"{StaticNodeData.GetNodeAttributes(rootElement.SerializedNode.NodeType).name} has child {StaticNodeData.GetNodeAttributes(childElement.SerializedNode.NodeType).name}");
                    } else {
                        Debug.Log($"ULTIMATE output has child {StaticNodeData.GetNodeAttributes(childElement.SerializedNode.NodeType).name}");
                    }
                    UnfoldElement(childElement, graphData);
                }
            }
            rootElement.Unfolded = true;
        }

        SerializedNode GetNodeByGuid(string guid, NodeData nodeData)
        {
            foreach (var node in nodeData.SerializedNodes)
            {
                if (node.NodeGuid == guid)
                {
                    return node;
                }
            }
            return null;
        }
    }
}

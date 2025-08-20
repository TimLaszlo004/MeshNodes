using UnityEngine;
using System.Collections.Generic;

namespace MeshNodes
{
    [System.Serializable]
    public enum RenderType
    {
        OnButtonPressed,
        Awake,
        Start,
        Update,
        FixedUpdate
    }

    public class PortPair
    {
        public int Child = 0;
        public int Self = 0;
        public PortPair(int child, int self) {
            this.Child = child;
            this.Self = self;
        }
    }

    public class RenderGraphElement
    {
        public bool Unfolded = false;
        public bool IsCached = false;
        public List<object> CachedValue = new List<object>();
        public SerializedNode SerializedNode;
        public List<RenderGraphElement> Children = new List<RenderGraphElement>();
        public List<PortPair> ChildrenPorts = new List<PortPair>();
        public RenderGraphElement Parent = null;
        List<SerializedNode> processedNodes = new List<SerializedNode>();
    }

    public class NodeRenderer : MonoBehaviour
    {
        [SerializeField]
        public NodeObject nodeObject;

        [SerializeField]
        public List<object> inputVariables = new List<object>();

        [SerializeField]
        RenderType renderType = RenderType.Awake;
        public RenderType RenderType
        {
            get { return renderType; }
        }

        private bool isGraphTreeBuilt = false;
        private RenderGraphElement rootElement = null;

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

        public void OnButtonPressed()
        {
            if (renderType == RenderType.OnButtonPressed)
            {
                RunGraph();
            }
        }


        void RunGraph(){
            if (rootElement == null || !isGraphTreeBuilt){
                BuildGraphTree();
            } else {
                ClearGraph(rootElement);
            }

            // run functions
            bool isFinished = false;
            RenderGraphElement currentElement = rootElement;
            while (!isFinished)
            {
                bool childsCompleted = true;
                bool isUltimate = currentElement.SerializedNode == null;
                foreach (var child in currentElement.Children)
                {
                    if (!isUltimate && child.SerializedNode.NodeType == NodeType.InputNode) {
                        child.CachedValue = inputVariables;
                        child.IsCached = true;
                    }
                    if (!child.IsCached)
                    {
                        childsCompleted = false;
                        currentElement = child;
                        isFinished = false;
                        break;
                    }
                }
                if (childsCompleted) {
                    // fetch data from childs
                    List<object> input = new List<object>(new object[StaticNodeData.GetNodeAttributes(currentElement.SerializedNode.NodeType).inputPorts.Count]);
                    for (int i = 0; i < currentElement.Children.Count; i++){
                        input[currentElement.ChildrenPorts[i].Self] = (currentElement.Children[i].CachedValue[currentElement.ChildrenPorts[i].Child]);
                    }
                    // run graph
                    if (currentElement.SerializedNode.NodeType == NodeType.OutputNode) {
                        isFinished = true;
                        break;
                    }
                    List<object> result = StaticNodeData.GetNodeAttributes(currentElement.SerializedNode.NodeType).Calculate(input);

                    // cache value
                    currentElement.CachedValue = result;
                    currentElement.IsCached = true;
                    currentElement = currentElement.Parent;
                }
            }
        }

        void BuildGraphTree(){
            NodeData nodeData = nodeObject.GraphData;
            rootElement = new RenderGraphElement();
            foreach (var nd in nodeData.SerializedNodes)
            {
                // Debug.Log($"Found node: {nd.NodeGuid} of type {StaticNodeData.GetNodeAttributes(nd.NodeType).name}");
                if (nd.NodeType == NodeType.OutputNode)
                {
                    var childElement = new RenderGraphElement { SerializedNode = nd, Parent = rootElement };
                    rootElement.Children.Add(childElement);
                    UnfoldElement(childElement, nodeData);
                }
            }
            isGraphTreeBuilt = true;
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
                if (edge.SourceNodeGuid == rootElement.SerializedNode.NodeGuid)
                {
                    var childElement = new RenderGraphElement { SerializedNode = GetNodeByGuid(edge.TargetNodeGuid, graphData), Parent = rootElement };
                    bool skip = false;
                    bool hasParent = childElement.Parent != null && childElement.Parent.SerializedNode != null;
                    RenderGraphElement currentParent = rootElement;
                    while (hasParent) {
                        if (StaticNodeData.IsSameNode(currentParent.SerializedNode, childElement.SerializedNode)) {
                            Debug.LogWarning($"WARNING: Loop detected in the graph while checking a(n) {StaticNodeData.GetNodeAttributes(childElement.SerializedNode.NodeType).name} node. Skipping edge to prevent infinite loop.");
                            skip = true;
                            break;
                        }
                        currentParent = currentParent.Parent;
                        hasParent = currentParent != null && currentParent.SerializedNode != null;
                    }


                    if (skip) continue;

                    rootElement.Children.Add(childElement);
                    rootElement.ChildrenPorts.Add(new PortPair(edge.TargetMemberID, edge.SourceMemberID));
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

        void printGraph(RenderGraphElement element, int depth = 0)
        {
            if (element == null) return;

            if (element.SerializedNode != null) {
                string indent = new string(' ', depth * 2);
                Debug.Log($"{indent}Node: {element.SerializedNode.NodeGuid} Type: {StaticNodeData.GetNodeAttributes(element.SerializedNode.NodeType).name}");
            }
            foreach (var child in element.Children)
            {
                printGraph(child, depth + 1);
            }
        }

        void ClearGraph(RenderGraphElement rootElement){
            rootElement.IsCached = false;
            rootElement.CachedValue = null;
            foreach (var child in rootElement.Children)
            {
                ClearGraph(child);
            }
        }
    }
}

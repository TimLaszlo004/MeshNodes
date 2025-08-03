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

    public class RenderGraphElement
    {
        public bool Unfolded = false;
        public bool IsCached = false;
        public List<object> CachedValue = new List<object>();
        public SerializedNode SerializedNode;
        public List<RenderGraphElement> Children = new List<RenderGraphElement>();
        public List<int> ChildrenPorts = new List<int>();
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
                        // set cached to true with inputs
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
                    Debug.Log(currentElement.SerializedNode.NodeType);
                    // fetch data from childs
                    List<object> input = new List<object>();
                    for (int i = 0; i < currentElement.Children.Count; i++){
                        // TODO: does all the ports need to be filled? if not this could fail (or multiple edges in output node?)
                        Debug.Log($"{i}: {currentElement.Children.Count}  -  {currentElement.ChildrenPorts.Count} {currentElement.Children[i].CachedValue.Count}");
                        input.Add(currentElement.Children[i].CachedValue[currentElement.ChildrenPorts[i]]);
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
                // Debug.Log($"Found edge: {edge.SourceNodeGuid} -> {edge.TargetNodeGuid}");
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
                    rootElement.ChildrenPorts.Add(edge.TargetMemberID);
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
    }
}

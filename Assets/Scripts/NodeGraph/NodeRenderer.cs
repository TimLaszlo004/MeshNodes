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

    [System.Serializable]
    public class InputVariable
    {
        public PortType type;

        public float floatValue;
        public int intValue;
        public bool boolValue;
        public Color colorValue;
        public Vector2 vector2Value;
        public Vector3 vector3Value;
        public Vector4 vector4Value;
        public Mesh meshValue;
        public GameObject gameObjectValue;
        public Transform transformValue;
        public Texture textureValue;

        public InputVariable(PortType type){
            this.type = type;
        }

        public InputVariable(PortType type, object value){
            this.type = type;
            SetValue(value);
        }

        // Extend with other supported types as needed

        public object GetValue()
        {
            switch (type)
            {
                case PortType.Float: return floatValue;
                case PortType.Int: return intValue;
                case PortType.Bool: return boolValue;
                case PortType.Color: return colorValue;
                case PortType.Vector2: return vector2Value;
                case PortType.Vector3: return vector3Value;
                case PortType.Vector4: return vector4Value;
                case PortType.Mesh: return meshValue;
                case PortType.GameObject: return gameObjectValue;
                case PortType.Transform: return transformValue;
                case PortType.Texture: return textureValue;
                default: return null;
            }
        }

        public void SetValue(object value)
        {
            switch (type)
            {
                case PortType.Float: floatValue = (float)value; break;
                case PortType.Int: intValue = (int)value; break;
                case PortType.Bool: boolValue = (bool)value; break;
                case PortType.Color: colorValue = (Color)value; break;
                case PortType.Vector2: vector2Value = (Vector2)value; break;
                case PortType.Vector3: vector3Value = (Vector3)value; break;
                case PortType.Vector4: vector4Value = (Vector4)value; break;
                case PortType.Mesh: meshValue = (Mesh)value; break;
                case PortType.GameObject: gameObjectValue = (GameObject)value; break;
                case PortType.Transform: transformValue = (Transform)value; break;
                case PortType.Texture: textureValue = (Texture)value; break;
            }
        }

        public void SetValue(PortType portType, object value)
        {
            this.type = portType;
            switch (type)
            {
                case PortType.Float: floatValue = (float)value; break;
                case PortType.Int: intValue = (int)value; break;
                case PortType.Bool: boolValue = (bool)value; break;
                case PortType.Color: colorValue = (Color)value; break;
                case PortType.Vector2: vector2Value = (Vector2)value; break;
                case PortType.Vector3: vector3Value = (Vector3)value; break;
                case PortType.Vector4: vector4Value = (Vector4)value; break;
                case PortType.Mesh: meshValue = (Mesh)value; break;
                case PortType.GameObject: gameObjectValue = (GameObject)value; break;
                case PortType.Transform: transformValue = (Transform)value; break;
                case PortType.Texture: textureValue = (Texture)value; break;
            }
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
        public List<RenderGraphElement> Parents = null;
        List<SerializedNode> processedNodes = new List<SerializedNode>();
    }

    public class NodeRenderer : MonoBehaviour
    {
        [SerializeField]
        public NodeObject nodeObject;

        [SerializeField]
        public List<InputVariable> inputVariables = new List<InputVariable>();
        List<object> inputVariablesWithObjects = new List<object>();


        List<object> cachedInputVariables = null;
        Dictionary<string, object> newVariables = new Dictionary<string, object>();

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
            InitializeInputVariables();
            // if (inputVariables.Count != inputVariablesWithObjects.Count) {
            // }
            if (rootElement == null || !isGraphTreeBuilt){
                BuildGraphTree();
            } else {
                CheckForChangesInInput(nodeObject.GraphData);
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
                        child.CachedValue = inputVariablesWithObjects;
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
                    List<object> result = StaticNodeData.GetNodeAttributes(currentElement.SerializedNode.NodeType).Calculate(input, newVariables, currentElement.SerializedNode.NodeGuid);

                    // cache value
                    currentElement.CachedValue = result;
                    currentElement.IsCached = true;
                    currentElement = currentElement.Parents[0];
                }
            }
        }

        void InitializeInputVariables(){
            inputVariablesWithObjects.Clear();
            foreach (var input in inputVariables)
            {
                inputVariablesWithObjects.Add(input.GetValue());
            }
        }

        void BuildGraphTree(){
            NodeData nodeData = nodeObject.GraphData;
            rootElement = new RenderGraphElement();
            foreach (var nd in nodeData.SerializedNodes)
            {
                if (nd.NodeType == NodeType.OutputNode)
                {
                    var childElement = new RenderGraphElement { SerializedNode = nd, Parents = new List<RenderGraphElement> { rootElement } };
                    rootElement.Children.Add(childElement);
                    UnfoldElement(childElement, nodeData);
                }
            }
            isGraphTreeBuilt = true;
        }

        Dictionary<string, RenderGraphElement> processedNodeGuids = new Dictionary<string, RenderGraphElement>();

        void UnfoldElement(RenderGraphElement rootElement, NodeData graphData)
        {
            if (rootElement == null || graphData == null)
                return;

            processedNodeGuids[rootElement.SerializedNode.NodeGuid] = rootElement;
            // find children and unfold them
            foreach (var edge in graphData.SerializedEdges)
            {
                if (edge.SourceNodeGuid == rootElement.SerializedNode.NodeGuid)
                {
                    RenderGraphElement childElement = null;
                    bool isAlreadyUnfolded = false;
                    if (processedNodeGuids.ContainsKey(edge.TargetNodeGuid)) {
                        // skip this thing and add parent to previously created RenderGraphElement
                        processedNodeGuids[edge.TargetNodeGuid].Parents.Add(rootElement);
                        childElement = processedNodeGuids[edge.TargetNodeGuid];
                        isAlreadyUnfolded = true;
                    } else {
                        childElement = new RenderGraphElement { SerializedNode = GetNodeByGuid(edge.TargetNodeGuid, graphData), Parents = new List<RenderGraphElement>(){rootElement} };
                    }
                    bool skip = false;
                    // bool hasParent = childElement.Parents != null && childElement.Parents[0] != null && childElement.Parents[0].SerializedNode != null;
                    // RenderGraphElement currentParent = rootElement;
                    List<RenderGraphElement> parents = new List<RenderGraphElement>() {rootElement};
                    while(true) {
                        if (parents.Count == 0){
                            break;
                        }
                        if (parents[0].SerializedNode == null) {
                            break;
                        }
                        if (StaticNodeData.IsSameNode(parents[0].SerializedNode, childElement.SerializedNode)){
                            Debug.LogWarning($"WARNING: Loop detected in the graph while checking a(n) {StaticNodeData.GetNodeAttributes(childElement.SerializedNode.NodeType).name} node. Skipping edge to prevent infinite loop.");
                            skip = true;
                            break;
                        } else {
                            parents.AddRange(parents[0].Parents);
                            parents.RemoveAt(0);
                        }
                    }
                    // while (hasParent) {
                    //     if (StaticNodeData.IsSameNode(currentParent.SerializedNode, childElement.SerializedNode)) {
                    //         Debug.LogWarning($"WARNING: Loop detected in the graph while checking a(n) {StaticNodeData.GetNodeAttributes(childElement.SerializedNode.NodeType).name} node. Skipping edge to prevent infinite loop.");
                    //         skip = true;
                    //         break;
                    //     }
                    //     currentParent = currentParent.Parents[0];
                    //     hasParent = currentParent != null && currentParent.SerializedNode != null;
                    // }

                    if (skip) continue;

                    rootElement.Children.Add(childElement);
                    rootElement.ChildrenPorts.Add(new PortPair(edge.TargetMemberID, edge.SourceMemberID));
                    if (!isAlreadyUnfolded){
                        UnfoldElement(childElement, graphData);
                    }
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
                Debug.Log($"{indent}Node: {element.SerializedNode.NodeGuid} Type: {StaticNodeData.GetNodeAttributes(element.SerializedNode.NodeType).name} cached: {element.IsCached}");
            }
            foreach (var child in element.Children)
            {
                printGraph(child, depth + 1);
            }
        }

        void ClearGraph(RenderGraphElement rootElement){
            if (rootElement == null)
                return;
            rootElement.IsCached = false;
            rootElement.CachedValue = null;
            foreach (var child in rootElement.Children)
            {
                ClearGraph(child);
            }
        }

        public void ClearGraph(){
            if (rootElement == null)
                return;

            ClearGraph(rootElement);
        }

        public void CheckForChangesInInput(NodeData graphData){
            if (rootElement == null)
                return;

            // Helper function to recursively find all InputNodes and return their RenderGraphElements
            void FindInputNodes(RenderGraphElement element, List<RenderGraphElement> inputNodes)
            {
                if (element == null) return;
                if (element.SerializedNode != null && element.SerializedNode.NodeType == NodeType.InputNode)
                {
                    inputNodes.Add(element);
                }
                foreach (var child in element.Children)
                {
                    FindInputNodes(child, inputNodes);
                }
            }

            // Helper function to mark all nodes from a given node up to the OutputNode as uncached
            void UncachePathToOutput(RenderGraphElement node)
            {
                List<RenderGraphElement> parents = new List<RenderGraphElement>(){node};
                while (parents.Count > 0)
                {
                    parents[0].IsCached = false;
                    parents[0].CachedValue = null;
                    if (parents[0].Parents != null) {
                        parents.AddRange(parents[0].Parents);
                    }
                    parents.RemoveAt(0);
                }
            }

            RenderGraphElement GetElementByNodeGuid(string nodeGuid, RenderGraphElement rootElement)
            {
                List<RenderGraphElement> elements = new List<RenderGraphElement>();
                elements.AddRange(rootElement.Children);
                while(elements.Count > 0)
                {
                    var element = elements[0];
                    if (element.SerializedNode != null){
                        if (element.SerializedNode.NodeGuid == nodeGuid){
                            return element;
                        } else {
                            elements.AddRange(element.Children);
                        }
                    }
                    elements.RemoveAt(0);
                }
                return null;
            }

            if (cachedInputVariables == null) {
                cachedInputVariables = new List<object>(inputVariablesWithObjects);
                return;
            }

            // Find all InputNodes in the graph
            List<RenderGraphElement> inputNodeElements = new List<RenderGraphElement>();
            FindInputNodes(rootElement, inputNodeElements);

            // For each InputNode, compare inputVariables with cachedInputVariables
            bool changed = false;
            foreach (var inputNode in inputNodeElements)
            {
                // Compare inputVariables and cachedInputVariables
                for (int i = 0; i < inputVariablesWithObjects.Count; i++)
                {
                    if ((inputVariablesWithObjects[i] == null && cachedInputVariables[i] != null) ||
                        (inputVariablesWithObjects[i] != null && !inputVariablesWithObjects[i].Equals(cachedInputVariables[i])))
                    {
                        foreach (var edge in graphData.SerializedEdges){
                            if(edge.TargetMemberID == i && GetNodeByGuid(edge.TargetNodeGuid, graphData).NodeGuid == inputNode.SerializedNode.NodeGuid){
                                UncachePathToOutput(GetElementByNodeGuid(edge.SourceNodeGuid, rootElement));
                            }
                        }
                        changed = true;
                    }
                }
            }
            if (changed)
            {
                List<RenderGraphElement> elements = new List<RenderGraphElement>();
                elements.AddRange(rootElement.Children);
                while(elements.Count > 0)
                {
                    var element = elements[0];
                    if (element.SerializedNode != null){
                        if (StaticNodeData.GetNodeAttributes(element.SerializedNode.NodeType).type == "Cloner"){
                            UncachePathToOutput(element);
                        }
                        elements.AddRange(element.Children);
                    }
                    elements.RemoveAt(0);
                }
                cachedInputVariables = new List<object>(inputVariablesWithObjects);
            }
        }

        public void DeleteUnusedMeshes() {
            Resources.UnloadUnusedAssets();
        }
    }
}

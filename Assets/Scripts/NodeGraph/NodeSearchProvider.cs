#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace MeshNodes
{
    public struct SearchContextElement
    {
        public object target { get; private set;}
        public string title { get; private set;}

        public SearchContextElement(object target, string title)
        {
            this.target = target;
            this.title = title;
        }
    }

    public class NodeSearchProvider : ScriptableObject, ISearchWindowProvider
    {
        private NodeEditorWindow editorWindow_;
        private NodeVisualElement nodeVisualElement_;
        private NodeGraphView graphView_;
        public bool nodeNeedsRepositioning { get; set; }

        // for outside port drops
        public Port activePort = null;
        public bool isInputPort = false;

        public Vector2 targetPosition { get; private set; }

        public void Initialize(NodeEditorWindow editorWindow,
            NodeVisualElement nodeVisualElement,
            NodeGraphView graphView)
        {
            editorWindow_ = editorWindow;
            nodeVisualElement_ = nodeVisualElement;
            graphView_ = graphView;
        }

        void OnDestroy()
        {

        }

        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
        {
            if (activePort != null) {
                return CreatePartialSearchTree();
            }
            List<SearchTreeEntry> tree = new List<SearchTreeEntry>();

            // Collect groupings from nodeTypes
            Dictionary<string, List<SearchContextElement>> groupedElements = new Dictionary<string, List<SearchContextElement>>();

            Dictionary<NodeType, NodeAttributes> nodeAttributesDict = StaticNodeData.GetNodeInformations();

            foreach (var kvp in nodeAttributesDict)
            {
                NodeAttributes attributes = kvp.Value;
                string group = attributes.type;
                string item = StaticNodeData.GetNodeDisplayName(attributes);

                if (!groupedElements.ContainsKey(group))
                    groupedElements[group] = new List<SearchContextElement>();

                groupedElements[group].Add(new SearchContextElement(kvp.Key, item));
            }

            // Add groups and their elements to the tree
            tree.Add(new SearchTreeGroupEntry(new GUIContent("Nodes"), 0));
            foreach (var group in groupedElements)
            {
                if (group.Key == "")
                {
                    foreach (var element in group.Value)
                    {
                        tree.Add(new SearchTreeEntry(new GUIContent(element.title)) { level = 1, userData = element.target });
                    }
                    continue;
                }
                tree.Add(new SearchTreeGroupEntry(new GUIContent(group.Key), 1));
                foreach (var element in group.Value)
                {
                    tree.Add(new SearchTreeEntry(new GUIContent(element.title)) { level = 2, userData = element.target });
                }
            }
            return tree;
        }

        private List<SearchTreeEntry> CreatePartialSearchTree()
        {
            if (activePort == null) {
                Debug.LogWarning("No nodes found for invalid port type");
                return null;
            }

            List<SearchTreeEntry> tree = new List<SearchTreeEntry>();

            Dictionary<NodeType, NodeAttributes> nodeAttributesDict = StaticNodeData.GetNodeInformations();


            // Add groups and their elements to the tree
            tree.Add(new SearchTreeGroupEntry(new GUIContent("Nodes"), 0));
            foreach (var nodeInfo in nodeAttributesDict)
            {
                if (nodeInfo.Value.type == ""){
                    continue;
                }
                // TODO: check if there is compatible port in the nodetype
                bool containsCompatiblePort = false;
                PortType activePortType = GetPortType(activePort);
                if (isInputPort) {
                    containsCompatiblePort = nodeInfo.Value.outputPorts.Contains(activePortType);
                } else {
                    containsCompatiblePort = nodeInfo.Value.inputPorts.Contains(activePortType);
                }
                if (containsCompatiblePort) {
                    tree.Add(new SearchTreeEntry(new GUIContent($"{nodeInfo.Value.type} / {StaticNodeData.GetNodeDisplayName(nodeInfo.Value)}")) { level = 1, userData = nodeInfo.Key });
                }
            }
            return tree;

        }

        public bool OnSelectEntry(SearchTreeEntry entry, SearchWindowContext context)
        {
            var windowMousePosition = editorWindow_.rootVisualElement.ChangeCoordinatesTo(editorWindow_.rootVisualElement.parent, context.screenMousePosition - editorWindow_.position.position);
            var graphMousePosition = graphView_.contentViewContainer.WorldToLocal(windowMousePosition);

            Dictionary<NodeType, NodeAttributes> nodeAttributesDict = StaticNodeData.GetNodeInformations();

            foreach (var kvp in nodeAttributesDict)
            {
                NodeAttributes attributes = kvp.Value;
                string item = attributes.name;
                if (entry.userData.ToString() == kvp.Value.name || entry.userData.ToString() == kvp.Value.name + "Node")
                {
                    NodeView newNode = nodeVisualElement_.AddNode(kvp.Key, kvp.Value, graphMousePosition);
                    if (activePort != null ){
                        NodeView node = activePort.node as NodeView;
                        if (isInputPort) {
                             SerializedEdge edge = new SerializedEdge(){
                                SourceNodeGuid = node.guid,
                                SourceMemberID = GetPortIndex(activePort),
                                TargetNodeGuid = newNode.guid,
                                TargetMemberID = kvp.Value.outputPorts.IndexOf(GetPortType(activePort))
                            };
                            nodeVisualElement_.AddSerializedEdge(edge);
                            nodeVisualElement_.AddEdge(edge);
                        } else {
                            SerializedEdge edge = new SerializedEdge(){
                                SourceNodeGuid = newNode.guid,
                                SourceMemberID = kvp.Value.inputPorts.IndexOf(GetPortType(activePort)),
                                TargetNodeGuid = node.guid,
                                TargetMemberID = GetPortIndex(activePort)
                            };
                            nodeVisualElement_.AddSerializedEdge(edge);
                            nodeVisualElement_.AddEdge(edge);
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        PortType GetPortType(Port port){
            NodeView nodeview = port.node as NodeView;
            int portindex = -1;
            for (int i = 0; i < nodeview.inputContainer.childCount; i++) {
                if (port == nodeview.inputContainer[i]) {
                    portindex = i;
                    return StaticNodeData.GetNodeAttributes(nodeview.type).inputPorts[i];
                }
            }
            for (int i = 0; i < nodeview.outputContainer.childCount; i++) {
                if (port == nodeview.outputContainer[i]) {
                    portindex = i;
                    if (nodeview.type == NodeType.InputNode) {
                        return nodeVisualElement_.GetInputPortTypes()[i];
                    }
                    return StaticNodeData.GetNodeAttributes(nodeview.type).outputPorts[i];
                }
            }
            return PortType.Invalid;
        }

        int GetPortIndex(Port port){
            NodeView nodeview = port.node as NodeView;
            for (int i = 0; i < nodeview.inputContainer.childCount; i++) {
                if (port == nodeview.inputContainer[i]) {
                    return i;
                }
            }
            for (int i = 0; i < nodeview.outputContainer.childCount; i++) {
                if (port == nodeview.outputContainer[i]) {
                    return i;
                }
            }
            return -1;
        }
    }
}
#endif

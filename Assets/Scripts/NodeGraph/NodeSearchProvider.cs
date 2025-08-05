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
        public PortType activePort = PortType.Invalid;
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
            if (activePort != PortType.Invalid) {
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
            if (activePort == PortType.Invalid) {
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
                if (true) {
                    tree.Add(new SearchTreeEntry(new GUIContent($"{nodeInfo.Value.type} / {StaticNodeData.GetNodeDisplayName(nodeInfo.Value)}")) { level = 1, userData = nodeInfo.Key });
                }
            }
            return tree;

        }

        public bool OnSelectEntry(SearchTreeEntry entry, SearchWindowContext context)
        {
            Debug.Log(entry.userData.ToString());
            var windowMousePosition = editorWindow_.rootVisualElement.ChangeCoordinatesTo(editorWindow_.rootVisualElement.parent, context.screenMousePosition - editorWindow_.position.position);
            var graphMousePosition = graphView_.contentViewContainer.WorldToLocal(windowMousePosition);

            Dictionary<NodeType, NodeAttributes> nodeAttributesDict = StaticNodeData.GetNodeInformations();

            foreach (var kvp in nodeAttributesDict)
            {
                NodeAttributes attributes = kvp.Value;
                string item = attributes.name;
                if (entry.userData.ToString() == kvp.Value.name || entry.userData.ToString() == kvp.Value.name + "Node")
                {
                    nodeVisualElement_.AddNode(kvp.Key, kvp.Value, graphMousePosition);
                    return true;
                }
            }
            return false;
        }
    }
}

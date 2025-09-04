using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Experimental.UIElements.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace MeshNodes
{
    public class NodeVisualElement : VisualElement
    {
        private NodeObject nodeObject_;
        private NodeGraphView graphView_;
        private NodeEditorWindow editorWindow_;
        private EdgeConnectorListener edgeConnectorListener_;
        private NodeSearchProvider searchProvider_;
        private IMGUIContainer helpBar_;
        private bool reloadGraph_;
        private int actionsSinceSave = 0;
        private List<ISelectable> lastSelection_ = new List<ISelectable>();

        public Action showInProjectRequested { get; set; }

        public NodeGraphView GraphView => graphView_;

        public NodeEditorWindow EditorWindow => editorWindow_;

        public NodeVisualElement(NodeEditorWindow editorWindow, NodeObject nodeObject)
        {
            editorWindow_ = editorWindow;
            nodeObject_ = nodeObject;
            nodeObject_.Deserialized += NodeVisualElementDataOnDeserialized;

            var toolbar = new IMGUIContainer(() =>
            {
                GUILayout.BeginHorizontal(EditorStyles.toolbar);
                if (GUILayout.Button("Save Asset", EditorStyles.toolbarButton))
                {
                    SaveAsset();
                }

                // GUILayout.Space(6);
                if (GUILayout.Button("Show In Project", EditorStyles.toolbarButton))
                {
                    showInProjectRequested?.Invoke();
                }
                GUILayout.Space(6);
                EditorGUILayout.LabelField("Add new input:", GUILayout.Width(100));
                string[] options = StaticNodeData.GetPortNamesArray().Skip(1).Take(StaticNodeData.GetPortNamesArray().Length - 2).ToArray();
                int selectedOption = EditorPrefs.GetInt("NodeVisualElement_SelectedOption", 0);
                int newSelectedOption = EditorGUILayout.Popup(selectedOption, options, GUILayout.Width(100));
                if (newSelectedOption != selectedOption)
                {
                    EditorPrefs.SetInt("NodeVisualElement_SelectedOption", newSelectedOption);
                    // Optionally handle option change here

                }
                GUILayout.Space(6);
                if (GUILayout.Button("Add", EditorStyles.toolbarButton))
                {
                    var portType = StaticNodeData.StringToPortType(options[newSelectedOption]);

                    nodeObject_.RegisterCompleteObjectUndo("Add Input Port");
                    actionsSinceSave++;
                    AddInputPort(portType);
                    nodeObject_.GraphData.InputPorts.Add(new PortEntry { Name = options[newSelectedOption], Type = portType });
                }


                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Show Documentation", EditorStyles.toolbarButton))
                {
                    Application.OpenURL("https://example.com");
                }
                GUILayout.EndHorizontal();
            });
            Add(toolbar);

            graphView_ = new NodeGraphView(nodeObject_, this)
            {
                name = "GraphView",
            };

            graphView_.SetupZoom(0.05f, ContentZoomer.DefaultMaxScale);
            graphView_.AddManipulator(new ContentDragger());
            graphView_.AddManipulator(new SelectionDragger());
            graphView_.AddManipulator(new RectangleSelector());
            graphView_.AddManipulator(new ClickSelector());
            graphView_.RegisterCallback<KeyDownEvent>(KeyDown);
            graphView_.style.flexGrow = 1;
            graphView_.graphViewChanged += GraphViewChanged;

            searchProvider_ = ScriptableObject.CreateInstance<NodeSearchProvider>();
            searchProvider_.Initialize(editorWindow, this, graphView_);

            edgeConnectorListener_ = new EdgeConnectorListener(this, searchProvider_);

            graphView_.nodeCreationRequest = (c) =>
            {
                searchProvider_.activePort = null;
                SearchWindow.Open(new SearchWindowContext(c.screenMousePosition), searchProvider_);
            };

            LoadElements();
            Add(graphView_);

            helpBar_ = new IMGUIContainer(() =>
            {
                GUILayout.BeginHorizontal(EditorStyles.toolbar);
                GUILayout.Label(StaticNodeData.UnselectedHelpMessage());
                GUILayout.EndHorizontal();
            });
            Add(helpBar_);
        }

        private void LoadElements()
        {
            bool errorCorrected = false;

            for (int i = nodeObject_.GraphData.SerializedNodes.Count - 1; i > -1; --i)
            {
                AddNode(nodeObject_.GraphData.SerializedNodes[i]);
            }

            for (int i = nodeObject_.GraphData.SerializedEdges.Count - 1; i > -1; --i)
            {
                if (!AddEdge(nodeObject_.GraphData.SerializedEdges[i]))
                {
                    Debug.LogWarning("Removing invalid edge from object");
                    nodeObject_.GraphData.SerializedEdges.RemoveAt(i);
                    errorCorrected = true;
                }
            }

            // foreach (var node in graphView_.nodes.ToList())
            // {

            // }

            if (errorCorrected)
            {
                SaveAsset();
            }
        }



        public void HandleGraphChanges()
        {
            if (reloadGraph_)
            {
                reloadGraph_ = false;

                foreach (var nodeView in graphView_.nodes.ToList())
                {
                    graphView_.RemoveElement(nodeView);
                }

                foreach (var edge in graphView_.edges.ToList())
                {
                    graphView_.RemoveElement(edge);
                }

                LoadElements();
            }
        }

        private void NodeVisualElementDataOnDeserialized()
        {
            reloadGraph_ = true;
        }

        private GraphViewChange GraphViewChanged(GraphViewChange graphViewChange)
        {
            Debug.Log("GraphViewChanged");

            if (graphViewChange.edgesToCreate != null)
            {
                nodeObject_.RegisterCompleteObjectUndo("Graph Edge Created.");
                actionsSinceSave++;
                foreach (var edge in graphViewChange.edgesToCreate)
                {
                    AddEdge(edge);
                }
            }

            if (graphViewChange.movedElements != null)
            {
                nodeObject_.RegisterCompleteObjectUndo("Graph Node Moved.");
                actionsSinceSave++;
                foreach (var element in graphViewChange.movedElements)
                {
                    NodeView node = element as NodeView;
                    foreach (var serializedNode in nodeObject_.GraphData.SerializedNodes)
                    {
                        if (serializedNode.NodeGuid == node.guid)
                        {
                            serializedNode.NodePosition = element.GetPosition().position;
                            break;
                        }
                    }
                }
            }

            if (graphViewChange.elementsToRemove != null)
            {
                nodeObject_.RegisterCompleteObjectUndo("Deleted Graph Elements.");
                actionsSinceSave++;

                foreach (var nodeView in graphViewChange.elementsToRemove.OfType<NodeView>())
                {
                    var serializedNode = new SerializedNode
                    {
                        NodeType = nodeView.type,
                        NodeGuid = nodeView.guid,
                        NodePosition = nodeView.position
                    };
                    foreach(var snode in nodeObject_.GraphData.SerializedNodes) {
                        if (StaticNodeData.IsSameNode(snode, serializedNode)) {
                            nodeObject_.GraphData.SerializedNodes.Remove(snode);
                            break;
                        }
                    }
                }

                foreach (var edge in graphViewChange.elementsToRemove.OfType<Edge>())
                {
                    var serializedEdge = SerializedEdgeFromEdge(edge);
                    foreach (var snode in nodeObject_.GraphData.SerializedEdges) {
                        if (StaticNodeData.IsSameEdge(snode, serializedEdge)) {
                            nodeObject_.GraphData.SerializedEdges.Remove(snode);
                            break;
                        }
                    }
                }
            }
            SetSavedStateIndicator();
            return graphViewChange;
        }

        public void CheckSelectionChanged() {
            var currentSelection = graphView_.selection.ToList();

            if (!AreSelectionsEqual(currentSelection, lastSelection_))
            {
                lastSelection_ = currentSelection;

                SelectionChanged(currentSelection);

                // var selectedNodes = currentSelection.OfType<Node>().ToList();
                // if (selectedNodes.Count == 1)
                // {
                //     OnSelectedNodeChanged?.Invoke($"Selected: {selectedNodes[0].title}");
                // }
                // else
                // {
                //     OnSelectedNodeChanged?.Invoke("No node selected or multiple selected");
                // }
            }
        }

        private bool AreSelectionsEqual(List<ISelectable> a, List<ISelectable> b)
        {
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i])) return false;
            }
            return true;
        }

        private void SelectionChanged(List<ISelectable> selection)
        {
            if (selection.Count == 1 && selection[0] is NodeView node)
            {
                helpBar_.Clear();
                helpBar_.Add(new IMGUIContainer(() =>
                {
                    GUILayout.BeginHorizontal(EditorStyles.toolbar);
                    GUILayout.Label(StaticNodeData.GetNodeAttributes(node.type).helpMessage);
                    GUILayout.EndHorizontal();
                }));
            }
            else
            {
                helpBar_.Clear();
                helpBar_.Add(new IMGUIContainer(() =>
                {
                    GUILayout.BeginHorizontal(EditorStyles.toolbar);
                    GUILayout.Label(StaticNodeData.UnselectedHelpMessage());
                    GUILayout.EndHorizontal();
                }));
            }
        }

        private void KeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Space && !evt.shiftKey && !evt.altKey && !evt.ctrlKey && !evt.commandKey)
            {
            }
            else if (evt.keyCode == KeyCode.F1)
            {
            }
            else if (evt.ctrlKey && evt.keyCode == KeyCode.S)
            {
                SaveAsset();
            }
            else if (evt.ctrlKey && evt.keyCode == KeyCode.C)
            {
                List<NodeView> selectedNodes = new List<NodeView>();
                foreach (var node in graphView_.selection)
                {
                    selectedNodes.Add(node as NodeView);
                }
                Vector2 screenMousePosition = evt.originalMousePosition;
                Vector2 windowMousePosition = editorWindow_.rootVisualElement.WorldToLocal(screenMousePosition);
                Vector2 graphMousePosition = graphView_.contentViewContainer.WorldToLocal(windowMousePosition);
                graphView_.Copy(selectedNodes, graphMousePosition);
            }
            else if (evt.ctrlKey && evt.keyCode == KeyCode.V)
            {
                Vector2 screenMousePosition = evt.originalMousePosition;
                Vector2 windowMousePosition = editorWindow_.rootVisualElement.WorldToLocal(screenMousePosition);
                Vector2 graphMousePosition = graphView_.contentViewContainer.WorldToLocal(windowMousePosition);
                graphView_.Paste(graphMousePosition);
            }
            else if (evt.ctrlKey && evt.keyCode == KeyCode.X)
            {
                List<NodeView> selectedNodes = new List<NodeView>();
                foreach (var node in graphView_.selection)
                {
                    selectedNodes.Add(node as NodeView);
                }
                Vector2 screenMousePosition = evt.originalMousePosition;
                Vector2 windowMousePosition = editorWindow_.rootVisualElement.WorldToLocal(screenMousePosition);
                Vector2 graphMousePosition = graphView_.contentViewContainer.WorldToLocal(windowMousePosition);
                graphView_.Copy(selectedNodes, graphMousePosition);
                graphView_.Delete(selectedNodes);
            }
            else if (evt.ctrlKey && evt.keyCode == KeyCode.Z)
            {
                actionsSinceSave--;
                SetSavedStateIndicator();
            }
        }

        private void SaveAsset(){
            UnityEditor.EditorUtility.SetDirty(nodeObject_);
            AssetDatabase.SaveAssetIfDirty(nodeObject_);
            actionsSinceSave = 0;
            SetSavedStateIndicator();
        }

        private bool IsForbiddenNodeType(NodeType nodeType)
        {
            if (nodeType == NodeType.InputNode) {
                foreach (var node in graphView_.nodes) {
                    if (node is NodeView nodeView) {
                        if (nodeView.type == NodeType.InputNode)
                        {
                            Debug.LogWarning("Input node already exists in the graph.");
                            return true;
                        }
                    }
                }
            }
            if (nodeType == NodeType.OutputNode) {
                foreach (var node in graphView_.nodes) {
                    if (node is NodeView nodeView) {
                        if (nodeView.type == NodeType.OutputNode)
                        {
                            Debug.LogWarning("Output node already exists in the graph.");
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        void SetSavedStateIndicator(){
            if (actionsSinceSave == 0) {
                Debug.Log("Saved");
                editorWindow_.titleContent = new GUIContent(nodeObject_.name);
            } else {
                Debug.Log("Unsaved");
                editorWindow_.titleContent = new GUIContent($"{nodeObject_.name}*");
            }
        }

        private void AddNode(SerializedNode serializedNode)
        {
            if (IsForbiddenNodeType(serializedNode.NodeType))
            {
                return;
            }
            if (!nodeObject_.GraphData.SerializedNodes.Contains(serializedNode)) {
                nodeObject_.GraphData.SerializedNodes.Add(serializedNode);
            }

            var nodeView = new NodeView(serializedNode);
            graphView_.AddElement(nodeView);
            nodeView.SetPosition(new Rect(serializedNode.NodePosition, new Vector2(200, 150)));
            AddPorts(nodeView, StaticNodeData.GetNodeAttributes(serializedNode.NodeType));
        }

        public NodeView AddNode(NodeType nodeType, NodeAttributes attributes, Vector2 graphMousePosition = default(Vector2))
        {
            nodeObject_.RegisterCompleteObjectUndo("New Node added");
            actionsSinceSave++;
            if (IsForbiddenNodeType(nodeType))
            {
                return null;
            }
            var serializedNode = new SerializedNode
            {
                NodeType = nodeType,
                NodeGuid = Guid.NewGuid().ToString(),
                NodePosition = graphMousePosition // Default position, can be adjusted later
            };

            nodeObject_.GraphData.SerializedNodes.Add(serializedNode);

            var nodeView = new NodeView(serializedNode);
            graphView_.AddElement(nodeView);
            nodeView.SetPosition(new Rect(serializedNode.NodePosition, new Vector2(200, 150)));
            AddPorts(nodeView, attributes);
            return nodeView;
        }

        public void RemoveNode(NodeView nodeView)
        {
            nodeObject_.RegisterCompleteObjectUndo("Removed node.");
            actionsSinceSave++;
            foreach (var node in nodeObject_.GraphData.SerializedNodes) {
                if (nodeView.guid == node.NodeGuid) {
                    nodeObject_.GraphData.SerializedNodes.Remove(node);
                    break;
                }
            }
            graphView_.RemoveElement(nodeView);
        }

        void AddPorts(NodeView node, NodeAttributes attributes)
        {
            bool skipNormalPortAddition = false;

            if (node.type == NodeType.InputNode) {
                foreach (var inputPort in nodeObject_.GraphData.InputPorts) {
                    AddInputPort(inputPort.Type, inputPort.Name);
                }
                skipNormalPortAddition = true;
            } else if (node.type == NodeType.OutputNode) {
                Port port = node.InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, null);
                port.portName = StaticNodeData.PortTypeToString(PortType.Any);
                port.AddManipulator(new EdgeConnector<Edge>(edgeConnectorListener_));
                node.inputContainer.Add(port);
                skipNormalPortAddition = true;
            }

            if (!skipNormalPortAddition) {
                attributes.inputPorts.ForEach(input =>
                {
                    Port port = node.InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Single, null);
                    port.portName = StaticNodeData.PortTypeToString(input);
                    port.AddManipulator(new EdgeConnector<Edge>(edgeConnectorListener_));
                    node.inputContainer.Add(port);
                });
                attributes.outputPorts.ForEach(output =>
                {
                    Port port = node.InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, null);
                    port.portName = StaticNodeData.PortTypeToString(output);
                    port.AddManipulator(new EdgeConnector<Edge>(edgeConnectorListener_));
                    node.outputContainer.Add(port);
                });
            }
            node.RefreshPorts();
            node.RefreshExpandedState();
        }

        private void AddInputPort(PortType portType, string name = "")
        {
            // nodeObject_.GraphData.InputPorts.Add(new PortEntry { Name = name, Type = portType });

            foreach (var nodeView in graphView_.nodes.OfType<NodeView>())
            {
                if (nodeView.type == NodeType.InputNode)
                {
                    Port port = nodeView.InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, null);
                    port.portName = StaticNodeData.PortTypeToString(portType);
                    port.AddManipulator(new EdgeConnector<Edge>(edgeConnectorListener_));

                    // Create the input field for the port name
                    int id = nodeView.outputContainer.childCount;
                    var nameField = new TextField
                    {
                        value = name == "" ? port.portName : name,
                        style = { flexGrow = 1, marginLeft = 4, marginRight = 4 }
                    };
                    nameField.RegisterValueChangedCallback(evt =>
                    {
                        nodeObject_.GraphData.SetInputPortName(id, evt.newValue);
                    });

                    nodeView.outputContainer.Add(port);
                    nodeView.inputContainer.Add(nameField);
                    nodeView.RefreshPorts();
                    nodeView.RefreshExpandedState();
                    break;
                }
            }
        }

        public void AddEdge(Edge edgeView)
        {
            nodeObject_.GraphData.SerializedEdges.Add(SerializedEdgeFromEdge(edgeView));

            edgeView.output.Connect(edgeView);
            edgeView.input.Connect(edgeView);
            graphView_.AddElement(edgeView);
        }

        public SerializedEdge SerializedEdgeFromEdge(Edge edgeView) {
            int sourcePortId = -1;
            int targetPortId = -1;
            NodeView sourceNode = edgeView.output.node as NodeView;
            NodeView targetNode = edgeView.input.node as NodeView;

            if (edgeView.output != null && edgeView.output.parent is VisualElement outputContainer)
            {
                sourcePortId = outputContainer.IndexOf(edgeView.output);
            }

            if (edgeView.input != null && edgeView.input.parent is VisualElement inputContainer)
            {
                targetPortId = inputContainer.IndexOf(edgeView.input);
            }

            nodeObject_.RegisterCompleteObjectUndo("Connect Edge");
            actionsSinceSave++;
            SerializedEdge serializedEdge = new SerializedEdge
            {
                SourceNodeGuid = targetNode.guid,
                SourceMemberID = targetPortId,
                TargetNodeGuid = sourceNode.guid,
                TargetMemberID = sourcePortId
            };
            return serializedEdge;
        }

        public bool AddEdge(SerializedEdge serializedEdge)
        {
            NodeView sourceNodeView = null;
            NodeView targetNodeView = null;
            int foundNodes = 0;
            foreach (var node in graphView_.nodes.ToList().OfType<NodeView>())
            {
                if (node.guid == serializedEdge.SourceNodeGuid){
                    sourceNodeView = node;
                    if (foundNodes == 0)
                    {
                        foundNodes = 1;
                    } else if (foundNodes == 1) {
                        foundNodes = 2;
                        break;
                    }
                }
                else if (node.guid == serializedEdge.TargetNodeGuid){
                    targetNodeView = node;
                    if (foundNodes == 0)
                    {
                        foundNodes = 1;
                    } else if (foundNodes == 1) {
                        foundNodes = 2;
                        break;
                    }
                }
            }
            if (foundNodes != 2)
            {
                Debug.LogWarning($"Could not find nodes for edge: {serializedEdge.SourceNodeGuid} -> {serializedEdge.TargetNodeGuid}");
                // TODO: delete invalid node and edge
                return false;
            }

            if (sourceNodeView.inputContainer.childCount <= serializedEdge.SourceMemberID ||
                targetNodeView.outputContainer.childCount <= serializedEdge.TargetMemberID)
            {
                Debug.LogWarning($"Invalid port indices for edge: {serializedEdge.SourceNodeGuid} ({sourceNodeView.inputContainer.childCount}) (<?{serializedEdge.TargetMemberID})-> {serializedEdge.TargetNodeGuid} ({targetNodeView.outputContainer.childCount}) (<?{serializedEdge.SourceMemberID})");
                return false;
            }

            Port sourcePortView = sourceNodeView.inputContainer[serializedEdge.SourceMemberID] as Port;
            Port targetPortView = targetNodeView.outputContainer[serializedEdge.TargetMemberID] as Port;

            var edgeView = new Edge
            {
                output = targetPortView,
                input = sourcePortView
            };
            edgeView.output.Connect(edgeView);
            edgeView.input.Connect(edgeView);
            graphView_.AddElement(edgeView);

            return true;
        }

        public void AddSerializedEdge(SerializedEdge edge) {
            nodeObject_.GraphData.SerializedEdges.Add(edge);
        }

        public List<PortType> GetInputPortTypes() {
            return nodeObject_.GraphData.InputPorts.Select(p => p.Type).ToList();
        }
    }
}

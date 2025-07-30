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
        private List<ISelectable> lastSelection_ = new List<ISelectable>();

        public Action saveRequested { get; set; }

        public Action showInProjectRequested { get; set; }

        public NodeGraphView GraphView => graphView_;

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
                    saveRequested?.Invoke();
                }

                GUILayout.Space(6);
                if (GUILayout.Button("Show In Project", EditorStyles.toolbarButton))
                {
                    showInProjectRequested?.Invoke();
                }

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Show Documentation", EditorStyles.toolbarButton))
                {
                    Application.OpenURL("https://example.com");
                }
                GUILayout.EndHorizontal();
            });
            Add(toolbar);

            graphView_ = new NodeGraphView(nodeObject_)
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
                saveRequested?.Invoke();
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

            if (graphViewChange.edgesToCreate != null)
            {
                nodeObject_.RegisterCompleteObjectUndo("Graph Edge Created.");
                foreach (var edge in graphViewChange.edgesToCreate)
                {
                    AddEdge(edge);
                }
            }

            if (graphViewChange.movedElements != null)
            {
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

                foreach (var nodeView in graphViewChange.elementsToRemove.OfType<NodeView>())
                {
                    var serializedNode = new SerializedNode
                    {
                        NodeType = nodeView.type,
                        NodeGuid = nodeView.guid,
                        NodePosition = nodeView.position
                    };
                    foreach(var snode in nodeObject_.GraphData.SerializedNodes) {
                        if (IsSameNode(snode, serializedNode)) {
                            nodeObject_.GraphData.SerializedNodes.Remove(snode);
                            break;
                        }
                    }
                }

                foreach (var edge in graphViewChange.elementsToRemove.OfType<Edge>())
                {
                    var serializedEdge = SerializedEdgeFromEdge(edge);
                    foreach (var snode in nodeObject_.GraphData.SerializedEdges) {
                        if (IsSameEdge(snode, serializedEdge)) {
                            nodeObject_.GraphData.SerializedEdges.Remove(snode);
                            break;
                        }
                    }
                }
            }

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

        private bool IsSameNode(SerializedNode nodeA, SerializedNode nodeB)
        {
            return nodeA.NodeGuid == nodeB.NodeGuid && nodeA.NodeType == nodeB.NodeType;
        }

        private bool IsSameEdge(SerializedEdge edgeA, SerializedEdge edgeB)
        {
            return edgeA.SourceNodeGuid == edgeB.SourceNodeGuid &&
                   edgeA.SourceMemberID == edgeB.SourceMemberID &&
                   edgeA.TargetNodeGuid == edgeB.TargetNodeGuid &&
                   edgeA.TargetMemberID == edgeB.TargetMemberID;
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
            }
        }

        private void AddNode(SerializedNode serializedNode)
        {
            if (!nodeObject_.GraphData.SerializedNodes.Contains(serializedNode)) {
                nodeObject_.GraphData.SerializedNodes.Add(serializedNode);
            }

            var nodeView = new NodeView(serializedNode);
            graphView_.AddElement(nodeView);
            nodeView.SetPosition(new Rect(serializedNode.NodePosition, new Vector2(200, 150)));
            AddPorts(nodeView, StaticNodeData.GetNodeAttributes(serializedNode.NodeType));
        }

        public void AddNode(NodeType nodeType, NodeAttributes attributes, Vector2 graphMousePosition = default(Vector2))
        {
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
        }

        void AddPorts(NodeView node, NodeAttributes attributes)
        {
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
            node.RefreshPorts();
            node.RefreshExpandedState();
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
            SerializedEdge serializedEdge = new SerializedEdge
            {
                SourceNodeGuid = targetNode.guid,
                SourceMemberID = sourcePortId,
                TargetNodeGuid = sourceNode.guid,
                TargetMemberID = targetPortId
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
                return false;

            }

            if (sourceNodeView.inputContainer.childCount <= serializedEdge.TargetMemberID ||
                targetNodeView.outputContainer.childCount <= serializedEdge.SourceMemberID)
            {
                Debug.LogWarning($"Invalid port indices for edge: {serializedEdge.SourceNodeGuid} ({sourceNodeView.inputContainer.childCount})-> {serializedEdge.TargetNodeGuid} ({targetNodeView.outputContainer.childCount})");
                return false;

            }

            Port sourcePortView = sourceNodeView.inputContainer[serializedEdge.TargetMemberID] as Port;
            Port targetPortView = targetNodeView.outputContainer[serializedEdge.SourceMemberID] as Port;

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
    }
}
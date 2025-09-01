using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
// using UnityEditor.Experimental.UIElements.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using System;

namespace MeshNodes
{
    [System.Serializable]
    public class NodeTypeCopyBuffer
    {
        public List<NodeType> nodeTypes = new List<NodeType>();
    }

	public class NodeGraphView : GraphView
	{
		public NodeObject NodeObject { get; private set; }
		NodeVisualElement visualElement_ = null;

		public struct NodeCopyData {
			public NodeType nodeType;
			public Vector2 relativePosition;
			public NodeCopyData(NodeType nodeType, Vector2 relativePosition)
			{
				this.nodeType = nodeType;
				this.relativePosition = relativePosition;
			}
		}
		List<NodeCopyData> copyBuffer = new List<NodeCopyData>() {new NodeCopyData { nodeType = NodeType.InputNode, relativePosition = new Vector2(-250, 100) }, new NodeCopyData { nodeType = NodeType.OutputNode, relativePosition = new Vector2(250, 100) }};

		public NodeGraphView()
		{
		}

		public NodeGraphView(NodeObject nodeObject, NodeVisualElement visualElement) : this()
		{
			NodeObject = nodeObject;
			visualElement_ = visualElement;
		}

		public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
		{
			var compatiblePorts = new List<Port>();

			foreach (var port in ports)
            {
                if (port == startPort || port.node == startPort.node || startPort.direction == port.direction)
                    continue;

				// get target port index
                int portIndex = -1;
                var container = port.direction == Direction.Input
                    ? port.node.inputContainer
                    : port.node.outputContainer;
                for (int i = 0; i < container.childCount; i++)
                {
                    if (container[i] == port)
                    {
                        portIndex = i;
                        break;
                    }
                }

                // get start port index
                int startPortIndex = -1;
                var startContainer = startPort.direction == Direction.Input
                    ? startPort.node.inputContainer
                    : startPort.node.outputContainer;


                for (int i = 0; i < startContainer.childCount; i++)
                {
                    if (startContainer[i] == startPort)
                    {
                        startPortIndex = i;
                        break;
                    }
                }

                var node = port.node as NodeView;
                var startNode = startPort.node as NodeView;

                PortType t1;
                if (startPort.direction == Direction.Input)
                {
                    t1 = StaticNodeData.GetNodeAttributes(startNode.type).inputPorts[startPortIndex];
                }
                else
                {
                    if (startNode.type == NodeType.InputNode)
                    {
                        if (startPortIndex < NodeObject.GraphData.InputPorts.Count && startPortIndex >= 0)
                            t1 = NodeObject.GraphData.InputPorts[startPortIndex].Type;
                        else {
                            Debug.LogWarning($"Start port index {startPortIndex} is out of range");
                            t1 = PortType.Any; // Fallback to Any if out of range
                        }
                    }
                    else
                    {
                        t1 = StaticNodeData.GetNodeAttributes(startNode.type).outputPorts[startPortIndex];
                    }
                }

				// get porttype for port
                PortType t2;
				if (port.direction == Direction.Input)
                {
                    t2 = StaticNodeData.GetNodeAttributes(node.type).inputPorts[portIndex];
                }
                else
                {
                    if (node.type == NodeType.InputNode)
                    {
                        if (portIndex < NodeObject.GraphData.InputPorts.Count && portIndex >= 0)
                        {
                            t2 = NodeObject.GraphData.InputPorts[portIndex].Type;
                        }
                        else
                        {
                            Debug.LogWarning($"Port index {portIndex} is out of range");
                            t2 = PortType.Any; // Fallback to Any if out of range
                        }
                    }
                    else
                    {
                        t2 = StaticNodeData.GetNodeAttributes(node.type).outputPorts[portIndex];
                    }
                }

                if (t1 == t2 || t2 == PortType.Any || t1 == PortType.Any) {
					compatiblePorts.Add(port);
					// if (t1 == PortType.Any && t2 == PortType.Any) {
					// 	// two any types cannot connect
					// } else {
					// 	compatiblePorts.Add(port);
					// }
                    continue;
                }


            }
			return compatiblePorts;
		}

		public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            base.BuildContextualMenu(evt);

            Vector2 screenMousePosition = evt.mousePosition;
            Vector2 windowMousePosition = visualElement_.EditorWindow.rootVisualElement.WorldToLocal(screenMousePosition);
            Vector2 graphMousePosition = contentViewContainer.WorldToLocal(windowMousePosition);

            List<NodeView> selectedNodes = new List<NodeView>();

            foreach (var element in selection)
            {
                if (element is NodeView node)
                    selectedNodes.Add(node);
            }

            RemoveAndReplaceMenuItem(evt.menu, "Copy", (e) => Copy(selectedNodes, graphMousePosition));
            RemoveAndReplaceMenuItem(evt.menu, "Cut", (e) => { Copy(selectedNodes, graphMousePosition); Delete(selectedNodes); });
            RemoveAndReplaceMenuItem(evt.menu, "Paste", (e) => Paste(graphMousePosition));
            RemoveAndReplaceMenuItem(evt.menu, "Duplicate", (e) => { Copy(selectedNodes, graphMousePosition); Paste(graphMousePosition); });
        }

        private void RemoveAndReplaceMenuItem(DropdownMenu menu, string actionName, Action<DropdownMenuAction> menuAction)
        {
            // DropdownMenu does not have a direct Remove method, but you can use RemoveItemAt
            // So, find the index of the item with the given name
            for (int i = 0; i < menu.MenuItems().Count; i++)
            {
                var item = menu.MenuItems()[i];
                if (item is DropdownMenuAction action && action.name == actionName)
                {
                    menu.RemoveItemAt(i);
                    // var newAction = new DropdownMenuAction(actionName, menuAction);
                    menu.InsertAction(i, actionName, menuAction);

                    break;
                }
            }
        }

        public void Copy(List<NodeView> selection, Vector2 graphMousePosition)
        {
            copyBuffer.Clear();
            foreach (var node in selection) {
                copyBuffer.Add(new NodeCopyData(node.type, node.position-graphMousePosition));
            }
        }

        public void Paste(Vector2 position)
        {
            foreach (var nodeData in copyBuffer){
                visualElement_.AddNode(nodeData.nodeType, StaticNodeData.GetNodeAttributes(nodeData.nodeType), nodeData.relativePosition + position);
            }
        }

        public void Delete(List<NodeView> selection){
            foreach (var node in selection){
                visualElement_.RemoveNode(node);
            }
        }
    }
}

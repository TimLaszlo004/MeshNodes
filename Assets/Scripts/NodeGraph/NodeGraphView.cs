using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
// using UnityEditor.Experimental.UIElements.GraphView;
using UnityEngine;

namespace MeshNodes
{
	public class NodeGraphView : GraphView
	{
		public NodeObject NodeObject { get; private set; }

		public NodeGraphView()
		{
		}

		public NodeGraphView(NodeObject nodeObject) : this()
		{
			NodeObject = nodeObject;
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

				// get porttype for startPort
                PortType t1;
                if (startPort.direction == Direction.Input)
                {
                    t1 = StaticNodeData.GetNodeAttributes(startNode.type).inputPorts[startPortIndex];
                }
                else
                {
                    t1 = StaticNodeData.GetNodeAttributes(startNode.type).outputPorts[startPortIndex];
                }

				// get porttype for port
                PortType t2;
				if (port.direction == Direction.Input)
                {
                    t2 = StaticNodeData.GetNodeAttributes(node.type).inputPorts[portIndex];
                }
                else
                {
                    t2 = StaticNodeData.GetNodeAttributes(node.type).outputPorts[portIndex];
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
	}
}
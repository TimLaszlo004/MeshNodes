#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
using UnityEditor.Experimental.UIElements.GraphView;
using UnityEngine;

namespace MeshNodes
{
    public class EdgeConnectorListener : IEdgeConnectorListener
    {
        private readonly NodeVisualElement nodeVisualElement_;
        private readonly NodeSearchProvider searchProvider_;

        public EdgeConnectorListener(NodeVisualElement nodeVisualElement, NodeSearchProvider searchProvider)
        {
            nodeVisualElement_ = nodeVisualElement;
            searchProvider_ = searchProvider;
        }

        public void OnDropOutsidePort(Edge edge, Vector2 position)
        {
            searchProvider_.activePort = null;

            var outputPort = edge.output;
            var originNode = outputPort?.node as NodeView;
            if (originNode != null)
            {
                var container = outputPort.parent;
                if (container != null)
                {
                    searchProvider_.activePort = outputPort;
                    searchProvider_.isInputPort = false;
                }
            } else {
                var inputPort = edge.input;
                var inputNode = inputPort?.node as NodeView;
                if (inputNode != null)
                {
                    var container = inputPort.parent;
                    if (container != null)
                    {
                        searchProvider_.activePort = inputPort;
                        searchProvider_.isInputPort = true;
                    }
                }
            }

            SearchWindow.Open(new SearchWindowContext(GUIUtility.GUIToScreenPoint(Event.current.mousePosition)), searchProvider_);
        }

        public void OnDrop(GraphView graphView, Edge edge)
        {
            // Already handled in NodeVisualElement.OnGraphChange AddEdge function (action can be added, but do not add new edge)
        }
    }
}
#endif

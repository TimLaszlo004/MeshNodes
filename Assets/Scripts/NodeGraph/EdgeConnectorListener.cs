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
            // Debug.Log("EdgeConnectorListener: OnDropOutsidePort called");
        }

        public void OnDrop(GraphView graphView, Edge edge)
        {
            // Debug.Log("EdgeConnectorListener: OnDrop called");
        }
    }
}
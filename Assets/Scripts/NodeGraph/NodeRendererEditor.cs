using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Callbacks;
using System.IO;

namespace MeshNodes
{
    [CustomEditor(typeof(NodeRenderer))]
    public class NodeRendererEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            // gather input variables from the NodeObject
            DrawDefaultInspector();
        }
    }
}
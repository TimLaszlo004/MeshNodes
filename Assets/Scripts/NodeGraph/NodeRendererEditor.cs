#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace MeshNodes
{
    [CustomEditor(typeof(NodeRenderer))]
    public class NodeRendererEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            NodeRenderer nodeRenderer = (NodeRenderer)target;

            serializedObject.Update();

            // Draw the serialized fields normally
            EditorGUILayout.PropertyField(serializedObject.FindProperty("nodeObject"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("renderType"));

            // Buttons
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 14,
                fixedHeight = 40,
                margin = new RectOffset(0, 0, 10, 10)
            };

            if (GUILayout.Button("CLEAR UNUSED MESHES", buttonStyle))
            {
                nodeRenderer.DeleteUnusedMeshes();
            }

            if (GUILayout.Button("CLEAR CACHE", buttonStyle))
            {
                nodeRenderer.ClearGraph();
            }

            if (nodeRenderer.RenderType == RenderType.OnButtonPressed)
            {
                if (GUILayout.Button("RENDER", buttonStyle))
                {
                    nodeRenderer.OnButtonPressed();
                }
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Input Variables", EditorStyles.boldLabel);

            // Draw custom fields for inputVariables
            if (nodeRenderer.nodeObject != null &&
                nodeRenderer.nodeObject.GraphData != null &&
                nodeRenderer.nodeObject.GraphData.InputPorts != null &&
                nodeRenderer.nodeObject.GraphData.InputPorts.Count > 0)
            {
                // Ensure inputVariables matches the number of ports
                if (nodeRenderer.inputVariables.Count != nodeRenderer.nodeObject.GraphData.InputPorts.Count)
                {
                    if (nodeRenderer.inputVariables.Count > nodeRenderer.nodeObject.GraphData.InputPorts.Count)
                    {
                        nodeRenderer.inputVariables.Clear();
                    }

                    while (nodeRenderer.inputVariables.Count < nodeRenderer.nodeObject.GraphData.InputPorts.Count)
                    {
                        nodeRenderer.inputVariables.Add(new InputVariable(PortType.Invalid));
                    }
                }

                // Draw UI for each port
                for (int i = 0; i < nodeRenderer.nodeObject.GraphData.InputPorts.Count; i++)
                {
                    var input = nodeRenderer.nodeObject.GraphData.InputPorts[i];

                    EditorGUI.BeginChangeCheck();

                    object newValue = null;

                    switch (input.Type)
                    {
                        case PortType.Float:
                            newValue = EditorGUILayout.FloatField(input.Name, nodeRenderer.inputVariables[i].GetValue() as float? ?? 0f);
                            break;

                        case PortType.Int:
                            newValue = EditorGUILayout.IntField(input.Name, nodeRenderer.inputVariables[i].GetValue() as int? ?? 0);
                            break;

                        case PortType.Bool:
                            newValue = EditorGUILayout.Toggle(input.Name, nodeRenderer.inputVariables[i].GetValue() as bool? ?? false);
                            break;

                        case PortType.Color:
                            newValue = EditorGUILayout.ColorField(input.Name, nodeRenderer.inputVariables[i].GetValue() as Color? ?? Color.white);
                            break;

                        case PortType.Vector2:
                            newValue = EditorGUILayout.Vector2Field(input.Name, nodeRenderer.inputVariables[i].GetValue() as Vector2? ?? Vector2.zero);
                            break;

                        case PortType.Vector3:
                            newValue = EditorGUILayout.Vector3Field(input.Name, nodeRenderer.inputVariables[i].GetValue() as Vector3? ?? Vector3.zero);
                            break;

                        case PortType.Vector4:
                            newValue = EditorGUILayout.Vector4Field(input.Name, nodeRenderer.inputVariables[i].GetValue() as Vector4? ?? Vector4.zero);
                            break;

                        case PortType.Mesh:
                            newValue = (Mesh)EditorGUILayout.ObjectField(input.Name, nodeRenderer.inputVariables[i].GetValue() as Mesh, typeof(Mesh), false);
                            break;

                        case PortType.GameObject:
                            newValue = (GameObject)EditorGUILayout.ObjectField(input.Name, nodeRenderer.inputVariables[i].GetValue() as GameObject, typeof(GameObject), true);
                            break;

                        case PortType.Transform:
                            newValue = (Transform)EditorGUILayout.ObjectField(input.Name, nodeRenderer.inputVariables[i].GetValue() as Transform, typeof(Transform), true);
                            break;

                        case PortType.Texture:
                            newValue = (Texture)EditorGUILayout.ObjectField(input.Name, nodeRenderer.inputVariables[i].GetValue() as Texture, typeof(Texture), false);
                            break;

                        case PortType.Vector3List:
                            newValue = nodeRenderer.inputVariables[i].GetValue() as List<Vector3>;
                            if (newValue == null)
                            {
                                newValue = new List<Vector3>();
                            }
                            EditorGUILayout.LabelField(input.Name);
                            int listSize = EditorGUILayout.IntField("\tSize", ((List<Vector3>)newValue).Count);
                            while (((List<Vector3>)newValue).Count < listSize)
                            {
                                ((List<Vector3>)newValue).Add(Vector3.zero);
                            }
                            while (((List<Vector3>)newValue).Count > listSize)
                            {
                                ((List<Vector3>)newValue).RemoveAt(((List<Vector3>)newValue).Count - 1);
                            }
                            for (int j = 0; j < ((List<Vector3>)newValue).Count; j++)
                            {
                                ((List<Vector3>)newValue)[j] = EditorGUILayout.Vector3Field($"\tElement {j}", ((List<Vector3>)newValue)[j]);
                            }
                            break;

                        default:
                            EditorGUILayout.LabelField($"Input Port: {input.Name} ({input.Type}) - Unsupported type");
                            break;
                    }

                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(nodeRenderer, $"Change {input.Name}");
                        nodeRenderer.inputVariables[i].SetValue(input.Type, newValue);
                        EditorUtility.SetDirty(nodeRenderer);
                    }
                }
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif

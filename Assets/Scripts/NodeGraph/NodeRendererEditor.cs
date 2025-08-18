using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;

namespace MeshNodes
{
    [CustomEditor(typeof(NodeRenderer))]
    public class NodeRendererEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            NodeRenderer nodeRenderer = (NodeRenderer)target;
            // NodeObject nodeObject;
            // List<object> inputVariables = new List<object>();
            // RenderType renderType = RenderType.Awake;
            serializedObject.Update();
            GUI.enabled = true;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("nodeObject"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("renderType"));
            if (nodeRenderer.RenderType == RenderType.OnButtonPressed) {
                // Show button options
                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                buttonStyle.fontStyle = FontStyle.Bold;
                buttonStyle.fontSize = 14;
                buttonStyle.fixedHeight = 40;
                buttonStyle.margin = new RectOffset(0, 0, 10, 10);

                if (GUILayout.Button("RENDER", buttonStyle))
                {
                    nodeRenderer.OnButtonPressed();
                }
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Input Variables", EditorStyles.boldLabel);

            if (nodeRenderer.nodeObject != null) {
                if (nodeRenderer.nodeObject.GraphData != null) {
                    if (nodeRenderer.nodeObject.GraphData.InputPorts != null && nodeRenderer.nodeObject.GraphData.InputPorts.Count > 0) {
                        // This means we have input requests, we hve to draw them to the inspector
                        if (nodeRenderer.inputVariables.Count != nodeRenderer.nodeObject.GraphData.InputPorts.Count) {
                            if (nodeRenderer.inputVariables.Count > nodeRenderer.nodeObject.GraphData.InputPorts.Count) {
                                // If inputVariables is larger, rebuild the whole thing (should not happen)
                                nodeRenderer.inputVariables.Clear();
                            }
                            while (nodeRenderer.inputVariables.Count < nodeRenderer.nodeObject.GraphData.InputPorts.Count) {
                                nodeRenderer.inputVariables.Add(null);
                            }
                        }
                    }
                }
                foreach (var input in nodeRenderer.nodeObject.GraphData.InputPorts) {
                    int inputIndex = nodeRenderer.nodeObject.GraphData.InputPorts.IndexOf(input);

                    if (input.Type == PortType.Float) {
                        float floatValue = nodeRenderer.inputVariables[inputIndex] == null ? 0f : nodeRenderer.inputVariables[inputIndex] is float ? (float)nodeRenderer.inputVariables[inputIndex] : 0f;
                        float newFloatValue = EditorGUILayout.FloatField(input.Name, floatValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newFloatValue;
                        }
                    }
                    else if(input.Type == PortType.Int) {
                        int intValue = nodeRenderer.inputVariables[inputIndex] == null ? 0 : nodeRenderer.inputVariables[inputIndex] is int ? (int)nodeRenderer.inputVariables[inputIndex] : 0;
                        int newIntValue = EditorGUILayout.IntField(input.Name, intValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newIntValue;
                        }
                    }
                    else if(input.Type == PortType.Bool) {
                        bool boolValue = nodeRenderer.inputVariables[inputIndex] == null ? false : nodeRenderer.inputVariables[inputIndex] is bool ? (bool)nodeRenderer.inputVariables[inputIndex] : false;
                        bool newBoolValue = EditorGUILayout.Toggle(input.Name, boolValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newBoolValue;
                        }
                    }
                    else if(input.Type == PortType.Color) {
                        Color colorValue = nodeRenderer.inputVariables[inputIndex] == null ? Color.white : nodeRenderer.inputVariables[inputIndex] is Color ? (Color)nodeRenderer.inputVariables[inputIndex] : Color.white;
                        Color newColorValue = EditorGUILayout.ColorField(input.Name, colorValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newColorValue;
                        }
                    }
                    else if(input.Type == PortType.Vector2) {
                        Vector2 vector2Value = nodeRenderer.inputVariables[inputIndex] == null ? Vector2.zero : nodeRenderer.inputVariables[inputIndex] is Vector2 ? (Vector2)nodeRenderer.inputVariables[inputIndex] : Vector2.zero;
                        Vector2 newVector2Value = EditorGUILayout.Vector2Field(input.Name, vector2Value);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newVector2Value;
                        }
                    }
                    else if(input.Type == PortType.Vector3) {
                        Vector3 vector3Value = nodeRenderer.inputVariables[inputIndex] == null ? Vector3.zero : nodeRenderer.inputVariables[inputIndex] is Vector3 ? (Vector3)nodeRenderer.inputVariables[inputIndex] : Vector3.zero;
                        Vector3 newVector3Value = EditorGUILayout.Vector3Field(input.Name, vector3Value);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newVector3Value;
                        }
                    }
                    else if(input.Type == PortType.Vector4) {
                        Vector4 vector4Value = nodeRenderer.inputVariables[inputIndex] == null ? Vector4.zero : nodeRenderer.inputVariables[inputIndex] is Vector4 ? (Vector4)nodeRenderer.inputVariables[inputIndex] : Vector4.zero;
                        Vector4 newVector4Value = EditorGUILayout.Vector4Field(input.Name, vector4Value);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newVector4Value;
                        }
                    }
                    else if(input.Type == PortType.Mesh) {
                        Mesh meshValue = nodeRenderer.inputVariables[inputIndex] as Mesh;
                        Mesh newMeshValue = (Mesh)EditorGUILayout.ObjectField(input.Name, meshValue, typeof(Mesh), false);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newMeshValue;
                        }
                    }
                    // else if(input.Type == PortType.SubMesh) {
                    //     SubMesh submeshValue = nodeRenderer.inputVariables[inputIndex] as SubMesh;
                    //     SubMesh newSubMeshValue = (SubMesh)EditorGUILayout.ObjectField(input.Name, submeshValue, typeof(SubMesh), true);
                    //     if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                    //     {
                    //         nodeRenderer.inputVariables[inputIndex] = newSubMeshValue;
                    //     }
                    // }
                    else if(input.Type == PortType.GameObject) {
                        GameObject goValue = nodeRenderer.inputVariables[inputIndex] as GameObject;
                        GameObject newGoValue = (GameObject)EditorGUILayout.ObjectField(input.Name, goValue, typeof(GameObject), true);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newGoValue;
                        }
                    }
                    else if(input.Type == PortType.Transform) {
                        Transform transformValue = nodeRenderer.inputVariables[inputIndex] as Transform;
                        Transform newTransformValue = (Transform)EditorGUILayout.ObjectField(input.Name, transformValue, typeof(Transform), true);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newTransformValue;
                        }
                    }
                    else if(input.Type == PortType.Texture) {
                        Texture textureValue = nodeRenderer.inputVariables[inputIndex] as Texture;
                        Texture newTextureValue = (Texture)EditorGUILayout.ObjectField(input.Name, textureValue, typeof(Texture), false);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex] = newTextureValue;
                        }
                    }
                    else {
                        EditorGUILayout.LabelField($"Input Port: {input.Name} ({input.Type}) - Unsupported type");
                    }
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}

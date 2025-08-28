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
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.fontSize = 14;
            buttonStyle.fixedHeight = 40;
            buttonStyle.margin = new RectOffset(0, 0, 10, 10);
            if (GUILayout.Button("CLEAR CACHE", buttonStyle))
            {
                nodeRenderer.ClearGraph();
            }
            if (nodeRenderer.RenderType == RenderType.OnButtonPressed) {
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
                                nodeRenderer.inputVariables.Add(new InputVariable(PortType.Invalid));
                            }
                        }
                    }
                }
                foreach (var input in nodeRenderer.nodeObject.GraphData.InputPorts) {
                    int inputIndex = nodeRenderer.nodeObject.GraphData.InputPorts.IndexOf(input);

                    if (input.Type == PortType.Float) {
                        float floatValue = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? 0f : nodeRenderer.inputVariables[inputIndex].GetValue() is float ? (float)nodeRenderer.inputVariables[inputIndex].GetValue() : 0f;
                        float newFloatValue = EditorGUILayout.FloatField(input.Name, floatValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Float, newFloatValue);
                        }
                    }
                    else if(input.Type == PortType.Int) {
                        int intValue = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? 0 : nodeRenderer.inputVariables[inputIndex].GetValue() is int ? (int)nodeRenderer.inputVariables[inputIndex].GetValue() : 0;
                        int newIntValue = EditorGUILayout.IntField(input.Name, intValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Int, newIntValue);
                        }
                    }
                    else if(input.Type == PortType.Bool) {
                        bool boolValue = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? false : nodeRenderer.inputVariables[inputIndex].GetValue() is bool ? (bool)nodeRenderer.inputVariables[inputIndex].GetValue() : false;
                        bool newBoolValue = EditorGUILayout.Toggle(input.Name, boolValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Bool, newBoolValue);
                        }
                    }
                    else if(input.Type == PortType.Color) {
                        Color colorValue = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? Color.white : nodeRenderer.inputVariables[inputIndex].GetValue() is Color ? (Color)nodeRenderer.inputVariables[inputIndex].GetValue() : Color.white;
                        Color newColorValue = EditorGUILayout.ColorField(input.Name, colorValue);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Color, newColorValue);
                        }
                    }
                    else if(input.Type == PortType.Vector2) {
                        Vector2 vector2Value = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? Vector2.zero : nodeRenderer.inputVariables[inputIndex].GetValue() is Vector2 ? (Vector2)nodeRenderer.inputVariables[inputIndex].GetValue() : Vector2.zero;
                        Vector2 newVector2Value = EditorGUILayout.Vector2Field(input.Name, vector2Value);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Vector2, newVector2Value);
                        }
                    }
                    else if(input.Type == PortType.Vector3) {
                        Vector3 vector3Value = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? Vector3.zero : nodeRenderer.inputVariables[inputIndex].GetValue() is Vector3 ? (Vector3)nodeRenderer.inputVariables[inputIndex].GetValue() : Vector3.zero;
                        Vector3 newVector3Value = EditorGUILayout.Vector3Field(input.Name, vector3Value);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Vector3, newVector3Value);
                        }
                    }
                    else if(input.Type == PortType.Vector4) {
                        Vector4 vector4Value = nodeRenderer.inputVariables[inputIndex].GetValue() == null ? Vector4.zero : nodeRenderer.inputVariables[inputIndex].GetValue() is Vector4 ? (Vector4)nodeRenderer.inputVariables[inputIndex].GetValue() : Vector4.zero;
                        Vector4 newVector4Value = EditorGUILayout.Vector4Field(input.Name, vector4Value);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Vector4, newVector4Value);
                        }
                    }
                    else if(input.Type == PortType.Mesh) {
                        Mesh meshValue = nodeRenderer.inputVariables[inputIndex].GetValue() as Mesh;
                        Mesh newMeshValue = (Mesh)EditorGUILayout.ObjectField(input.Name, meshValue, typeof(Mesh), false);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Mesh, newMeshValue);
                        }
                    }
                    // else if(input.Type == PortType.SubMesh) {
                    //     SubMesh submeshValue = nodeRenderer.inputVariables[inputIndex].GetValue() as SubMesh;
                    //     SubMesh newSubMeshValue = (SubMesh)EditorGUILayout.ObjectField(input.Name, submeshValue, typeof(SubMesh), true);
                    //     if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                    //     {
                    //         nodeRenderer.inputVariables[inputIndex].SetValue(PortType.SubMesh, newSubMeshValue);
                    //     }
                    // }
                    else if(input.Type == PortType.GameObject) {
                        GameObject goValue = nodeRenderer.inputVariables[inputIndex].GetValue() as GameObject;
                        GameObject newGoValue = (GameObject)EditorGUILayout.ObjectField(input.Name, goValue, typeof(GameObject), true);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.GameObject, newGoValue);
                        }
                    }
                    else if(input.Type == PortType.Transform) {
                        Transform transformValue = nodeRenderer.inputVariables[inputIndex].GetValue() as Transform;
                        Transform newTransformValue = (Transform)EditorGUILayout.ObjectField(input.Name, transformValue, typeof(Transform), true);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Transform, newTransformValue);
                        }
                    }
                    else if(input.Type == PortType.Texture) {
                        Texture textureValue = nodeRenderer.inputVariables[inputIndex].GetValue() as Texture;
                        Texture newTextureValue = (Texture)EditorGUILayout.ObjectField(input.Name, textureValue, typeof(Texture), false);
                        if (nodeRenderer.inputVariables != null && nodeRenderer.inputVariables.Count > inputIndex)
                        {
                            nodeRenderer.inputVariables[inputIndex].SetValue(PortType.Texture, newTextureValue);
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

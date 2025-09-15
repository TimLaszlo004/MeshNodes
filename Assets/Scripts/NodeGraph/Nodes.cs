using System.Collections.Generic;
using System;
using UnityEngine;

namespace MeshNodes
{
    public enum NodeType
    {
        InputNode,
        OutputNode,
        // PRIMITIVES
        PlaneNode,
        CubeNode,
        SphereNode,
        CylinderNode,
        CapsuleNode,
        TorusNode,
        TextureNode,
        WhiteNoiseNode,
        ConstantNode,
        Vector2Node,
        Vector3Node,
        Vector4Node,
        // CONVERTERS
        TransformToGameObjectNode,
        GameObjectToTransformNode,
        MeshToSubMeshNode,
        SubMeshToMeshNode,
        TextureToSubMeshNode,
        // MODIFIERS
        SubdivideNode,
        ExtrudeNode,
        BevelNode,
        SmoothNode,
        MergeNode,
        MergeVertsByDistanceNode,
        SubtractMeshNode,
        UnionMeshNode,
        IntersectMeshNode,
        InflateToMeshNode,
        UVfromViewNode,
        UVScaleNode,
        UVOffsetNode,
        UVRotateNode,
        UVFlipNode,
        InstantiateNode,
        MeshToPointsInstantiateNode,
        RaycastHitPositionNode,
        MoveSubMeshNode,
        SetMeshOfGameObjectNode,
        // OPERATORS
        MaxNode,
        MinNode,
        AddNode,
        AverageNode,
        SubtractNode,
        SumNode,
        MultiplyNode,
        DivideNode,
        // CLONERS
        CloneMeshNode,
        CloneTextureNode,
        CloneTransformNode,
        CloneGameObjectNode,
        CloneSubMeshNode
    }

    public enum PortType
    {
        Any,
        Mesh,
        SubMesh,
        Vector2,
        Vector3,
        Vector4,
        Float,
        Color,
        Int,
        Bool,
        GameObject,
        Transform,
        Texture,
        Invalid
    }

    public class NodeAttributes{
        public string type; // (primitive, converter, modifier, operator)
        public string name;
        public string helpMessage = "DEFAULT HELP MESSAGE";
        public List<PortType> inputPorts;
        public List<PortType> outputPorts;
        public Func<List<object>, Dictionary<string, object>, string, List<object>> Calculate = null;

    }

    public class StaticNodeData {
        private static Dictionary<NodeType, NodeAttributes> nodeTypeInformation_;
        public static Dictionary<NodeType, NodeAttributes> GetNodeInformations()
        {
            if (nodeTypeInformation_ == null)
            {
                nodeTypeInformation_ = new Dictionary<NodeType, NodeAttributes>
                {
                    { NodeType.InputNode, new NodeAttributes { type = "", name = "InputNode", helpMessage = "Input variables: add input ports with the toolbar button and set them in the Inspector", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){}, Calculate = defaultCalc } },
                    { NodeType.OutputNode, new NodeAttributes { type = "", name = "OutputNode", helpMessage = "Connect nodes to evaluate them and their children", inputPorts = new List<PortType>(){PortType.Any}, outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    // PRIMITIVES
                    { NodeType.PlaneNode, new NodeAttributes { type = "Primitive", name = "PlaneNode", helpMessage = "Plane Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = PlaneCalc} },
                    { NodeType.CubeNode, new NodeAttributes { type = "Primitive", name = "CubeNode", helpMessage = "Cube Mesh", inputPorts = new List<PortType>(){}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CubeCalc} },
                    { NodeType.SphereNode, new NodeAttributes { type = "Primitive", name = "SphereNode", helpMessage = "Sphere Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = SphereCalc }},
                    { NodeType.CylinderNode, new NodeAttributes { type = "Primitive", name = "CylinderNode", helpMessage = "Cylinder Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CylinderCalc }},
                    { NodeType.CapsuleNode, new NodeAttributes { type = "Primitive", name = "CapsuleNode", helpMessage = "Capsule Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CapsuleCalc }},
                    { NodeType.TorusNode, new NodeAttributes { type = "Primitive", name = "TorusNode", helpMessage = "Torus Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = TorusCalc }},
                    { NodeType.TextureNode, new NodeAttributes { type = "Primitive", name = "TextureNode", helpMessage = "Texture Map", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Texture}, Calculate = TextureCalc } },
                    { NodeType.WhiteNoiseNode, new NodeAttributes { type = "Primitive", name = "WhiteNoiseNode", helpMessage = "White Noise Texture", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Texture}, Calculate = WhiteNoiseCalc} },
                    { NodeType.ConstantNode, new NodeAttributes { type = "Primitive", name = "ConstantNode", helpMessage = "Integer variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Int}, Calculate = ConstantCalc } },
                    { NodeType.Vector2Node, new NodeAttributes { type = "Primitive", name = "Vector2Node", helpMessage = "Vector2 (float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Vector2}, Calculate = Vector2Calc } },
                    { NodeType.Vector3Node, new NodeAttributes { type = "Primitive", name = "Vector3Node", helpMessage = "Vector3 (float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Vector3}, Calculate = Vector3Calc } },
                    { NodeType.Vector4Node, new NodeAttributes { type = "Primitive", name = "Vector4Node", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Vector4}, Calculate = Vector4Calc } },
                    // CONVERTERS
                    { NodeType.TransformToGameObjectNode, new NodeAttributes { type = "Converter", name = "TransformToGameObjectNode", helpMessage = "Get GameObject of Transform", inputPorts = new List<PortType>(){PortType.Transform}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = TransformToGameObjectCalc} },
                    { NodeType.GameObjectToTransformNode, new NodeAttributes { type = "Converter", name = "GameObjectToTransformNode", helpMessage = "Get Transform of GameObject", inputPorts = new List<PortType>(){PortType.GameObject}, outputPorts = new List<PortType>(){PortType.Transform}, Calculate = GameObjectToTransformCalc} },
                    { NodeType.MeshToSubMeshNode, new NodeAttributes { type = "Converter", name = "MeshToSubMeshNode", helpMessage = "Convert Mesh to Submesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.SubMesh}, Calculate = MeshToSubMeshCalc} },
                    { NodeType.SubMeshToMeshNode, new NodeAttributes { type = "Converter", name = "SubMeshToMeshNode", helpMessage = "Convert Submesh to Mesh", inputPorts = new List<PortType>(){PortType.SubMesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = SubMeshToMeshCalc} },
                    { NodeType.TextureToSubMeshNode, new NodeAttributes { type = "Converter", name = "TextureToSubMeshNode", helpMessage = "Convert TextureMap to SubMesh", inputPorts = new List<PortType>(){PortType.Mesh, PortType.Texture}, outputPorts = new List<PortType>(){PortType.SubMesh}, Calculate = TextureToSubMeshCalc} },
                    // MODIFIERS
                    { NodeType.SubdivideNode, new NodeAttributes { type = "Modifier", name = "SubdivideNode", helpMessage = "Subdivide the mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = SubdivideCalc } },
                    { NodeType.ExtrudeNode, new NodeAttributes { type = "Modifier", name = "ExtrudeNode", helpMessage = "Extrude faces (selected by SubMesh) of mesh (Mesh) by fixed units (Float)", inputPorts = new List<PortType>(){PortType.Mesh, PortType.SubMesh, PortType.Float}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = ExtrudeCalc } },
                    { NodeType.BevelNode, new NodeAttributes { type = "Modifier", name = "BevelNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = BevelCalc } },
                    { NodeType.SmoothNode, new NodeAttributes { type = "Modifier", name = "SmoothNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SmoothCalc } },
                    { NodeType.MergeNode, new NodeAttributes { type = "Modifier", name = "MergeNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MergeCalc } },
                    { NodeType.MergeVertsByDistanceNode, new NodeAttributes { type = "Modifier", name = "MergeVertsByDistanceNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MergeVertsByDistanceCalc } },
                    { NodeType.SubtractMeshNode, new NodeAttributes { type = "Modifier", name = "SubtractMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SubtractMeshCalc } },
                    { NodeType.UnionMeshNode, new NodeAttributes { type = "Modifier", name = "UnionMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UnionMeshCalc } },
                    { NodeType.IntersectMeshNode, new NodeAttributes { type = "Modifier", name = "IntersectMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = IntersectMeshCalc } },
                    { NodeType.InflateToMeshNode, new NodeAttributes { type = "Modifier", name = "InflateToMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = InflateToMeshCalc } },
                    { NodeType.UVfromViewNode, new NodeAttributes { type = "Modifier", name = "UVfromViewNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UVfromViewCalc } },
                    { NodeType.UVScaleNode, new NodeAttributes { type = "Modifier", name = "UVScaleNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UVScaleCalc } },
                    { NodeType.UVOffsetNode, new NodeAttributes { type = "Modifier", name = "UVOffsetNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UVOffsetCalc } },
                    { NodeType.UVRotateNode, new NodeAttributes { type = "Modifier", name = "UVRotateNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UVRotateCalc } },
                    { NodeType.UVFlipNode, new NodeAttributes { type = "Modifier", name = "UVFlipNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UVFlipCalc } },
                    { NodeType.InstantiateNode, new NodeAttributes { type = "Modifier", name = "InstantiateNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = InstantiateCalc } },
                    { NodeType.MeshToPointsInstantiateNode, new NodeAttributes { type = "Modifier", name = "MeshToPointsInstantiateNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MeshToPointsInstantiateCalc } },
                    { NodeType.RaycastHitPositionNode, new NodeAttributes { type = "Modifier", name = "RaycastHitPositionNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = RaycastHitPositionCalc } },
                    { NodeType.MoveSubMeshNode, new NodeAttributes { type = "Modifier", name = "MoveSubMeshNode", helpMessage = "Moves submesh of a mesh by Vector3, relatively", inputPorts = new List<PortType>(){PortType.Mesh, PortType.SubMesh, PortType.Vector3}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = MoveSubMeshCalc } },
                    { NodeType.SetMeshOfGameObjectNode, new NodeAttributes { type = "Modifier", name = "SetMeshOfGameObjectNode", helpMessage = "Set mesh of GameObject (gets MeshFilter if there is one, else creates one and then sets the mesh)", inputPorts = new List<PortType>(){PortType.GameObject, PortType.Mesh}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = SetMeshOfGameObjectCalc } },
                    // OPERATORS
                    { NodeType.MaxNode, new NodeAttributes { type = "Operator", name = "MaxNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MaxCalc } },
                    { NodeType.MinNode, new NodeAttributes { type = "Operator", name = "MinNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MinCalc } },
                    { NodeType.AddNode, new NodeAttributes { type = "Operator", name = "AddNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = AddCalc } },
                    { NodeType.AverageNode, new NodeAttributes { type = "Operator", name = "AverageNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = AverageCalc } },
                    { NodeType.SubtractNode, new NodeAttributes { type = "Operator", name = "SubtractNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SubtractCalc } },
                    { NodeType.SumNode, new NodeAttributes { type = "Operator", name = "SumNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SumCalc } },
                    { NodeType.MultiplyNode, new NodeAttributes { type = "Operator", name = "MultiplyNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MultiplyCalc } },
                    { NodeType.DivideNode, new NodeAttributes { type = "Operator", name = "DivideNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = DivideCalc } },
                    // CLONERS
                    { NodeType.CloneMeshNode, new NodeAttributes { type = "Cloner", name = "CloneMeshNode", helpMessage = "Copy Mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneMeshCalc} },
                    { NodeType.CloneTextureNode, new NodeAttributes { type = "Cloner", name = "CloneTextureNode", helpMessage = "Copy Mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneTextureCalc} },
                    { NodeType.CloneTransformNode, new NodeAttributes { type = "Cloner", name = "CloneTransformNode", helpMessage = "Copy Mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneTransformCalc} },
                    { NodeType.CloneGameObjectNode, new NodeAttributes { type = "Cloner", name = "CloneGameObjectNode", helpMessage = "Copy Mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneGameObjectCalc} },
                    { NodeType.CloneSubMeshNode, new NodeAttributes { type = "Cloner", name = "CloneSubMeshNode", helpMessage = "Copy Mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneSubMeshCalc} },
                };
            }
            return nodeTypeInformation_;
        }

        public static NodeAttributes GetNodeAttributes(NodeType type)
        {
            if (nodeTypeInformation_ == null)
            {
                GetNodeInformations();
            }
            if (nodeTypeInformation_.TryGetValue(type, out NodeAttributes attributes))
            {
                return attributes;
            }
            return new NodeAttributes { type = "Unknown", name = "UnknownNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() };
        }

        public static string GetNodeDisplayName(NodeAttributes attributes)
        {
            if (attributes.name.EndsWith("Node"))
            {
                return attributes.name.Substring(0, attributes.name.Length - "Node".Length);
            }
            return attributes.name;
        }

        public static string PortTypeToString(PortType type)
        {
            return type switch
            {
                PortType.Any => "Any",
                PortType.Mesh => "Mesh",
                PortType.SubMesh => "SubMesh",
                PortType.Vector2 => "Vector2",
                PortType.Vector3 => "Vector3",
                PortType.Vector4 => "Vector4",
                PortType.Float => "Float",
                PortType.Color => "Color",
                PortType.Int => "Int",
                PortType.Bool => "Bool",
                PortType.GameObject => "GameObject",
                PortType.Transform => "Transform",
                PortType.Texture => "Texture",
                PortType.Invalid => "Invalid",
                _ => "Unknown"
            };
        }

        public static string UnselectedHelpMessage()
        {
            return "Select a node to view help message...";
        }

        public static bool IsSameNode(SerializedNode nodeA, SerializedNode nodeB)
        {
            return nodeA.NodeGuid == nodeB.NodeGuid && nodeA.NodeType == nodeB.NodeType;
        }

        public static bool IsSameEdge(SerializedEdge edgeA, SerializedEdge edgeB)
        {
            return edgeA.SourceNodeGuid == edgeB.SourceNodeGuid &&
                   edgeA.SourceMemberID == edgeB.SourceMemberID &&
                   edgeA.TargetNodeGuid == edgeB.TargetNodeGuid &&
                   edgeA.TargetMemberID == edgeB.TargetMemberID;
        }

        public static string[] GetPortNamesArray()
        {
            var values = Enum.GetValues(typeof(PortType));
            var names = new string[values.Length];
            int i = 0;
            foreach (PortType type in values)
            {
                names[i++] = PortTypeToString(type);
            }
            return names;
        }

        public static PortType StringToPortType(string name)
        {
            foreach (PortType type in Enum.GetValues(typeof(PortType)))
            {
                if (PortTypeToString(type).Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return type;
                }
            }
            return PortType.Any;
        }

        private static List<object> defaultCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Default calculation");
            return new List<object>();
        }

        private static List<object> PlaneCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Plane calculation");
            return new List<object>();
        }

        private static List<object> CubeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Cube calculation");
            return new List<object>();
        }

        private static List<object> SphereCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Sphere calculation");
            return new List<object>();
        }

        private static List<object> CylinderCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Cylinder calculation");
            return new List<object>();
        }

        private static List<object> CapsuleCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Capsule calculation");
            return new List<object>();
        }

        private static List<object> TorusCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Torus calculation");
            return new List<object>();
        }

        private static List<object> TextureCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Texture calculation");
            return new List<object>();
        }

        private static List<object> WhiteNoiseCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("WhiteNoise calculation");
            return new List<object>();
        }

        private static List<object> ConstantCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Constant calculation");
            return new List<object>();
        }

        private static List<object> Vector2Calc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Vector2 calculation");
            return new List<object>();
        }

        private static List<object> Vector3Calc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Vector3 calculation");
            return new List<object>();
        }

        private static List<object> Vector4Calc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Vector4 calculation");
            return new List<object>();
        }

        private static List<object> TransformToGameObjectCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("TransformToGameObject calculation");
            return new List<object>();
        }

        private static List<object> GameObjectToTransformCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("GameObjectToTransform calculation");
            return new List<object>();
        }

        private static List<object> MeshToSubMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("MeshToSubMesh calculation");
            return new List<object>();
        }

        private static List<object> SubMeshToMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("SubMeshToMesh calculation");
            return new List<object>();
        }

        private static List<object> TextureToSubMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;
            Texture2D texture = input[1] as Texture2D;

            if (mesh == null) {
                Debug.LogWarning("Mesh is null");
                return new List<object>();
            }
            if (texture == null) {
                Debug.LogWarning("Texture is null");
                return new List<object>();
            }

            Dictionary<int, float> vertexWeightDict = new Dictionary<int, float>();

            if (mesh != null && texture != null)
            {
                Vector3[] vertices = mesh.vertices;
                Vector2[] uvs = mesh.uv;

                for (int i = 0; i < vertices.Length; i++)
                {
                    Vector2 uv = (uvs != null && uvs.Length > i) ? uvs[i] : Vector2.zero;

                    // Clamp UVs to [0,1] just in case
                    float u = Mathf.Clamp01(uv.x);
                    float v = Mathf.Clamp01(uv.y);

                    // Convert UV to texture pixel coordinates
                    int x = Mathf.Clamp(Mathf.RoundToInt(u * (texture.width - 1)), 0, texture.width - 1);
                    int y = Mathf.Clamp(Mathf.RoundToInt(v * (texture.height - 1)), 0, texture.height - 1);

                    vertexWeightDict[i] = texture.GetPixel(x, y).r;
                }
            }

            return new List<object>(){new SubMesh(vertexWeightDict)};
        }

        private static List<object> CloneMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;
            if (cachedNewVars.ContainsKey(nodeID))
            {
                Mesh cachedMesh = cachedNewVars[nodeID] as Mesh;
                cachedMesh.SetVertices(mesh.vertices);
                cachedMesh.SetNormals(mesh.normals);
                cachedMesh.SetUVs(0, mesh.uv);
                cachedMesh.SetTriangles(mesh.triangles, 0);
                return new List<object>(){cachedMesh};
            } else {
                Mesh newMesh = UnityEngine.Object.Instantiate(mesh);
                cachedNewVars[nodeID] = newMesh;
                return new List<object>(){newMesh};
            }
        }

        private static List<object> CloneTextureCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Texture2D texture = input[0] as Texture2D;
            if (cachedNewVars.ContainsKey(nodeID))
            {
                Texture2D cachedTexture = cachedNewVars[nodeID] as Texture2D;
                Graphics.CopyTexture(texture, cachedTexture);
                return new List<object>(){cachedTexture};
            } else {
                Texture2D newTex = new Texture2D(texture.width, texture.height, texture.format, false);
                Graphics.CopyTexture(texture, newTex);
                cachedNewVars[nodeID] = newTex;
                return new List<object>(){newTex};
            }
        }

        private static List<object> CloneGameObjectCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            GameObject gameObject = input[0] as GameObject;
            if (cachedNewVars.ContainsKey(nodeID))
            {
                GameObject cachedGameObject = cachedNewVars[nodeID] as GameObject;
                if (cachedGameObject != null && gameObject != null)
                {
                    cachedGameObject.transform.position = gameObject.transform.position;
                    cachedGameObject.transform.rotation = gameObject.transform.rotation;
                    cachedGameObject.transform.localScale = gameObject.transform.localScale;

                    foreach (Transform child in cachedGameObject.transform)
                    {
                        UnityEngine.Object.Destroy(child.gameObject);
                    }

                    foreach (Transform child in gameObject.transform)
                    {
                        UnityEngine.Object.Instantiate(child.gameObject, cachedGameObject.transform);
                    }
                }
                return new List<object>() { cachedGameObject };
            }
            else
            {
                GameObject newGameObject = UnityEngine.Object.Instantiate(gameObject);
                cachedNewVars[nodeID] = newGameObject;
                return new List<object>() { newGameObject };
            }
        }

        private static List<object> CloneTransformCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Transform transform = input[0] as Transform;
            if (cachedNewVars.ContainsKey(nodeID))
            {
                Transform cachedTransform = cachedNewVars[nodeID] as Transform;
                if (cachedTransform != null && transform != null)
                {
                    cachedTransform.position = transform.position;
                    cachedTransform.rotation = transform.rotation;
                    cachedTransform.localScale = transform.localScale;
                }
                return new List<object>() { cachedTransform };
            }
            else
            {
                Transform newTransform = new GameObject("ClonedTransform").transform;
                if (transform != null)
                {
                    newTransform.position = transform.position;
                    newTransform.rotation = transform.rotation;
                    newTransform.localScale = transform.localScale;
                }
                cachedNewVars[nodeID] = newTransform;
                return new List<object>() { newTransform };
            }
        }

        private static List<object> CloneSubMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            // TODO
            SubMesh subMesh = input[0] as SubMesh;
            if (cachedNewVars.ContainsKey(nodeID))
            {
                SubMesh cachedSubMesh = cachedNewVars[nodeID] as SubMesh;
                return new List<object>(){cachedSubMesh};
            } else {
                SubMesh newSubMesh = new SubMesh(subMesh);
                cachedNewVars[nodeID] = newSubMesh;
                return new List<object>(){newSubMesh};
            }
        }

        private static List<object> SubdivideCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Subdivide calculation");
            return new List<object>();
        }

        private static List<object> ExtrudeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Extrude calculation");
            return new List<object>();
        }

        private static List<object> BevelCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Bevel calculation");
            return new List<object>();
        }

        private static List<object> SmoothCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Smooth calculation");
            return new List<object>();
        }

        private static List<object> MergeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Merge calculation");
            return new List<object>();
        }

        private static List<object> MergeVertsByDistanceCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("MergeVertsByDistance calculation");
            return new List<object>();
        }

        private static List<object> SubtractMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("SubtractMesh calculation");
            return new List<object>();
        }

        private static List<object> UnionMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("UnionMesh calculation");
            return new List<object>();
        }

        private static List<object> IntersectMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("IntersectMesh calculation");
            return new List<object>();
        }

        private static List<object> InflateToMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("InflateToMesh calculation");
            return new List<object>();
        }

        private static List<object> UVfromViewCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("UVfromView calculation");
            return new List<object>();
        }

        private static List<object> UVScaleCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("UVScale calculation");
            return new List<object>();
        }

        private static List<object> UVOffsetCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("UVOffset calculation");
            return new List<object>();
        }

        private static List<object> UVRotateCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("UVRotate calculation");
            return new List<object>();
        }

        private static List<object> UVFlipCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("UVFlip calculation");
            return new List<object>();
        }

        private static List<object> InstantiateCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Instantiate calculation");
            return new List<object>();
        }

        private static List<object> MeshToPointsInstantiateCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("MeshToPointsInstantiate calculation");
            return new List<object>();
        }

        private static List<object> RaycastHitPositionCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("RaycastHitPosition calculation");
            return new List<object>();
        }

        private static List<object> MoveSubMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;
            SubMesh subMesh = input[1] as SubMesh;
            Vector3 vector = (Vector3)input[2];

            if (mesh == null || subMesh == null)
            {
                Debug.LogWarning("MoveSubMeshCalc: mesh or subMesh is null.");
                return new List<object>();
            }

            Vector3[] vertices = mesh.vertices;
            foreach (var kvp in subMesh.submesh)
            {
                int index = kvp.Key;
                float weight = kvp.Value;
                if (index >= 0 && index < vertices.Length)
                {
                    vertices[index] += weight * vector;
                }
            }

            mesh.vertices = vertices;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();

            return new List<object> { mesh };
        }

        private static List<object> SetMeshOfGameObjectCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            GameObject gameObject  = input[0] as GameObject;
            Mesh mesh  = input[1] as Mesh;

            MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
            if (meshFilter == null)
            {
                meshFilter = gameObject.AddComponent<MeshFilter>();
            }
            meshFilter.sharedMesh = mesh;

            return new List<object>(){gameObject};
        }

        private static List<object> MaxCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Max calculation");
            return new List<object>();
        }

        private static List<object> MinCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Min calculation");
            return new List<object>();
        }

        private static List<object> AddCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Add calculation");
            return new List<object>();
        }

        private static List<object> AverageCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Average calculation");
            return new List<object>();
        }

        private static List<object> SubtractCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Subtract calculation");
            return new List<object>();
        }

        private static List<object> SumCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Sum calculation");
            return new List<object>();
        }

        private static List<object> MultiplyCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Multiply calculation");
            return new List<object>();
        }

        private static List<object> DivideCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Divide calculation");
            return new List<object>();
        }

    }


}

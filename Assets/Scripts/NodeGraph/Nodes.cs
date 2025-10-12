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
        // CONVERTERS
        TransformToGameObjectNode,
        GameObjectToTransformNode,
        MeshToSubMeshNode,
        TextureToSubMeshNode,
        // MODIFIERS
        SubdivideNode,
        ExtrudeNode,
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
        PlaceAlongVector3ListWithRepeatAndStretchNode,
        PlaceAlongVector3ListWithStretchNode,
        PlaceAlongVector3ListNode,
        PlaceToVector3ListNode,
        // OPERATORS
        MaxNode,
        MinNode,
        AddNode,
        AverageNode,
        SubtractNode,
        SumNode,
        MultiplyNode,
        DivideNode,
        DistanceNode,
        BoundingBoxSizeNode,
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
        Vector3List,
        Invalid
    }

    [System.Serializable]
    public class InputVariable
    {
        public PortType type;

        public float floatValue;
        public int intValue;
        public bool boolValue;
        public Color colorValue;
        public Vector2 vector2Value;
        public Vector3 vector3Value;
        public Vector4 vector4Value;
        public Mesh meshValue;
        public GameObject gameObjectValue;
        public Transform transformValue;
        public Texture textureValue;
        public List<Vector3> vector3ListValue;

        public InputVariable(PortType type){
            this.type = type;
        }

        public InputVariable(PortType type, object value){
            this.type = type;
            SetValue(value);
        }

        // Extend with other supported types as needed

        public object GetValue()
        {
            switch (type)
            {
                case PortType.Float: return floatValue;
                case PortType.Int: return intValue;
                case PortType.Bool: return boolValue;
                case PortType.Color: return colorValue;
                case PortType.Vector2: return vector2Value;
                case PortType.Vector3: return vector3Value;
                case PortType.Vector4: return vector4Value;
                case PortType.Mesh: return meshValue;
                case PortType.GameObject: return gameObjectValue;
                case PortType.Transform: return transformValue;
                case PortType.Texture: return textureValue;
                case PortType.Vector3List: return vector3ListValue;
                default: return null;
            }
        }

        public void SetValue(object value)
        {
            switch (type)
            {
                case PortType.Float: floatValue = (float)value; break;
                case PortType.Int: intValue = (int)value; break;
                case PortType.Bool: boolValue = (bool)value; break;
                case PortType.Color: colorValue = (Color)value; break;
                case PortType.Vector2: vector2Value = (Vector2)value; break;
                case PortType.Vector3: vector3Value = (Vector3)value; break;
                case PortType.Vector4: vector4Value = (Vector4)value; break;
                case PortType.Mesh: meshValue = (Mesh)value; break;
                case PortType.GameObject: gameObjectValue = (GameObject)value; break;
                case PortType.Transform: transformValue = (Transform)value; break;
                case PortType.Texture: textureValue = (Texture)value; break;
                case PortType.Vector3List: vector3ListValue = (List<Vector3>)value; break;
            }
        }

        public void SetValue(PortType portType, object value)
        {
            this.type = portType;
            switch (type)
            {
                case PortType.Float: floatValue = (float)value; break;
                case PortType.Int: intValue = (int)value; break;
                case PortType.Bool: boolValue = (bool)value; break;
                case PortType.Color: colorValue = (Color)value; break;
                case PortType.Vector2: vector2Value = (Vector2)value; break;
                case PortType.Vector3: vector3Value = (Vector3)value; break;
                case PortType.Vector4: vector4Value = (Vector4)value; break;
                case PortType.Mesh: meshValue = (Mesh)value; break;
                case PortType.GameObject: gameObjectValue = (GameObject)value; break;
                case PortType.Transform: transformValue = (Transform)value; break;
                case PortType.Texture: textureValue = (Texture)value; break;
                case PortType.Vector3List: vector3ListValue = (List<Vector3>)value; break;
            }
        }
    }

    public class NodeAttributes{
        public string type; // (primitive, converter, modifier, operator)
        public string name;
        public string helpMessage = "Default help message";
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
                    // CONVERTERS
                    { NodeType.TransformToGameObjectNode, new NodeAttributes { type = "Converter", name = "TransformToGameObjectNode", helpMessage = "Get GameObject of Transform", inputPorts = new List<PortType>(){PortType.Transform}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = TransformToGameObjectCalc} },
                    { NodeType.GameObjectToTransformNode, new NodeAttributes { type = "Converter", name = "GameObjectToTransformNode", helpMessage = "Get Transform of GameObject", inputPorts = new List<PortType>(){PortType.GameObject}, outputPorts = new List<PortType>(){PortType.Transform}, Calculate = GameObjectToTransformCalc} },
                    { NodeType.MeshToSubMeshNode, new NodeAttributes { type = "Converter", name = "MeshToSubMeshNode", helpMessage = "Convert Mesh to Submesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.SubMesh}, Calculate = MeshToSubMeshCalc} },
                    { NodeType.TextureToSubMeshNode, new NodeAttributes { type = "Converter", name = "TextureToSubMeshNode", helpMessage = "Convert TextureMap to SubMesh", inputPorts = new List<PortType>(){PortType.Mesh, PortType.Texture}, outputPorts = new List<PortType>(){PortType.SubMesh}, Calculate = TextureToSubMeshCalc} },
                    // MODIFIERS
                    { NodeType.SubdivideNode, new NodeAttributes { type = "Modifier", name = "SubdivideNode", helpMessage = "Subdivide the mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = SubdivideCalc } },
                    { NodeType.ExtrudeNode, new NodeAttributes { type = "Modifier", name = "ExtrudeNode", helpMessage = "Extrude faces (selected by SubMesh) of mesh (Mesh) by fixed units (Float)", inputPorts = new List<PortType>(){PortType.Mesh, PortType.SubMesh, PortType.Float}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = ExtrudeCalc } },
                    { NodeType.SmoothNode, new NodeAttributes { type = "Modifier", name = "SmoothNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SmoothCalc } },
                    { NodeType.MergeNode, new NodeAttributes { type = "Modifier", name = "MergeNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MergeCalc } },
                    { NodeType.MergeVertsByDistanceNode, new NodeAttributes { type = "Modifier", name = "MergeVertsByDistanceNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MergeVertsByDistanceCalc } },
                    { NodeType.SubtractMeshNode, new NodeAttributes { type = "Modifier", name = "SubtractMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SubtractMeshCalc } },
                    { NodeType.UnionMeshNode, new NodeAttributes { type = "Modifier", name = "UnionMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = UnionMeshCalc } },
                    { NodeType.IntersectMeshNode, new NodeAttributes { type = "Modifier", name = "IntersectMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = IntersectMeshCalc } },
                    { NodeType.InflateToMeshNode, new NodeAttributes { type = "Modifier", name = "InflateToMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(){PortType.Mesh, PortType.Mesh, PortType.Float}, outputPorts = new List<PortType>(), Calculate = InflateToMeshCalc } },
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
                    { NodeType.PlaceAlongVector3ListWithRepeatAndStretchNode, new NodeAttributes { type = "Modifier", name = "PlaceAlongVector3ListWithRepeatAndStretchNode", helpMessage = "Places GameObject along Vector3 list", inputPorts = new List<PortType>(){PortType.GameObject, PortType.Vector3List}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = PlaceAlongVector3ListWithRepeatAndStretchCalc } },
                    { NodeType.PlaceAlongVector3ListWithStretchNode, new NodeAttributes { type = "Modifier", name = "PlaceAlongVector3ListWithStretchNode", helpMessage = "Places GameObject along Vector3 list", inputPorts = new List<PortType>(){PortType.GameObject, PortType.Vector3List}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = PlaceAlongVector3ListWithStretchCalc } },
                    { NodeType.PlaceAlongVector3ListNode, new NodeAttributes { type = "Modifier", name = "PlaceAlongVector3ListNode", helpMessage = "Places GameObject along Vector3 list", inputPorts = new List<PortType>(){PortType.GameObject, PortType.Vector3List}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = PlaceAlongVector3ListCalc } },
                    { NodeType.PlaceToVector3ListNode, new NodeAttributes { type = "Modifier", name = "PlaceToVector3ListNode", helpMessage = "Places GameObject along Vector3 list", inputPorts = new List<PortType>(){PortType.GameObject, PortType.Vector3List}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = PlaceToVector3ListCalc } },
                    // OPERATORS
                    { NodeType.MaxNode, new NodeAttributes { type = "Operator", name = "MaxNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MaxCalc } },
                    { NodeType.MinNode, new NodeAttributes { type = "Operator", name = "MinNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MinCalc } },
                    { NodeType.AddNode, new NodeAttributes { type = "Operator", name = "AddNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = AddCalc } },
                    { NodeType.AverageNode, new NodeAttributes { type = "Operator", name = "AverageNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = AverageCalc } },
                    { NodeType.SubtractNode, new NodeAttributes { type = "Operator", name = "SubtractNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SubtractCalc } },
                    { NodeType.SumNode, new NodeAttributes { type = "Operator", name = "SumNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = SumCalc } },
                    { NodeType.MultiplyNode, new NodeAttributes { type = "Operator", name = "MultiplyNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = MultiplyCalc } },
                    { NodeType.DivideNode, new NodeAttributes { type = "Operator", name = "DivideNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = DivideCalc } },
                    { NodeType.DistanceNode, new NodeAttributes { type = "Operator", name = "DistanceNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = DistanceCalc } },
                    { NodeType.BoundingBoxSizeNode, new NodeAttributes { type = "Operator", name = "BoundingBoxSizeNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = BoundingBoxSizeCalc } },
                    // CLONERS
                    { NodeType.CloneMeshNode, new NodeAttributes { type = "Cloner", name = "CloneMeshNode", helpMessage = "Copy Mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneMeshCalc} },
                    { NodeType.CloneTextureNode, new NodeAttributes { type = "Cloner", name = "CloneTextureNode", helpMessage = "Copy Texture", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneTextureCalc} },
                    { NodeType.CloneTransformNode, new NodeAttributes { type = "Cloner", name = "CloneTransformNode", helpMessage = "Copy Transform (instantiates new GameObject for it)", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneTransformCalc} },
                    { NodeType.CloneGameObjectNode, new NodeAttributes { type = "Cloner", name = "CloneGameObjectNode", helpMessage = "Copy GameObject", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneGameObjectCalc} },
                    { NodeType.CloneSubMeshNode, new NodeAttributes { type = "Cloner", name = "CloneSubMeshNode", helpMessage = "Copy SubMesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = CloneSubMeshCalc} },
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
                PortType.Vector3List => "Vector3List",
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
            return input;
        }

        private static List<object> PlaneCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh planePrimitive = Variables.PrimitiveMeshes.Plane;
            return new List<object>(){planePrimitive};
        }

        private static List<object> CubeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh cubePrimitive = Variables.PrimitiveMeshes.Cube;
            return new List<object>(){cubePrimitive};
        }

        private static List<object> SphereCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh spherePrimitive = Variables.PrimitiveMeshes.Sphere;
            return new List<object>(){spherePrimitive};
        }

        private static List<object> CylinderCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh cylinderPrimitive = Variables.PrimitiveMeshes.Cylinder;
            return new List<object>(){cylinderPrimitive};
        }

        private static List<object> CapsuleCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh capsulePrimitive = Variables.PrimitiveMeshes.Capsule;
            return new List<object>(){capsulePrimitive};
        }

        private static List<object> TransformToGameObjectCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Transform transform = input[0] as Transform;
            if (transform == null)
            {
                Debug.LogWarning("Transform is null");
                return new List<object>(){null};
            }
            return new List<object>(){transform.gameObject};
        }

        private static List<object> GameObjectToTransformCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Transform transform = input[0] as Transform;
            return new List<object>(){transform.gameObject};
        }

        private static List<object> MeshToSubMeshCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;
            Dictionary<int, float> vertexWeightDict = new Dictionary<int, float>();
            if (mesh != null)
            {
                for (int i = 0; i < mesh.vertexCount; i++)
                {
                    vertexWeightDict[i] = 1.0f;
                }
                return new List<object>(){new SubMesh(vertexWeightDict)};
            } else {
                Debug.LogWarning("Mesh is null");
                return new List<object>(){new SubMesh()};
            }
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
            SubMesh subMesh = input[0] as SubMesh;
            if (cachedNewVars.ContainsKey(nodeID))
            {
                SubMesh cachedSubMesh = cachedNewVars[nodeID] as SubMesh;
                cachedSubMesh.SetDict(subMesh.GetDict());
                return new List<object>(){cachedSubMesh};
            } else {
                SubMesh newSubMesh = new SubMesh(subMesh);
                cachedNewVars[nodeID] = newSubMesh;
                return new List<object>(){newSubMesh};
            }
        }

        private static List<object> SubdivideCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;

            if (mesh == null)
            {
                Debug.LogWarning("SubdivideCalc: mesh is null.");
                return new List<object>();
            }

            List<Vector3> newVertices = new List<Vector3>(mesh.vertices);
            List<int> newTriangles = new List<int>();

            Dictionary<(int, int), int> edgeMidpointCache = new Dictionary<(int, int), int>();

            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                int v0 = triangles[i];
                int v1 = triangles[i + 1];
                int v2 = triangles[i + 2];

                int m01 = GetOrCreateMidpoint(v0, v1, vertices, newVertices, edgeMidpointCache);
                int m12 = GetOrCreateMidpoint(v1, v2, vertices, newVertices, edgeMidpointCache);
                int m20 = GetOrCreateMidpoint(v2, v0, vertices, newVertices, edgeMidpointCache);

                newTriangles.Add(v0);
                newTriangles.Add(m01);
                newTriangles.Add(m20);

                newTriangles.Add(v1);
                newTriangles.Add(m12);
                newTriangles.Add(m01);

                newTriangles.Add(v2);
                newTriangles.Add(m20);
                newTriangles.Add(m12);

                newTriangles.Add(m01);
                newTriangles.Add(m12);
                newTriangles.Add(m20);
            }

            mesh.vertices = newVertices.ToArray();
            mesh.triangles = newTriangles.ToArray();
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();

            int GetOrCreateMidpoint(int indexA, int indexB, Vector3[] originalVertices, List<Vector3> newVertices, Dictionary<(int, int), int> cache)
            {
                (int, int) edgeKey = indexA < indexB ? (indexA, indexB) : (indexB, indexA);

                if (cache.TryGetValue(edgeKey, out int midpointIndex))
                {
                    return midpointIndex;
                }

                Vector3 midpoint = (originalVertices[indexA] + originalVertices[indexB]) * 0.5f;
                midpointIndex = newVertices.Count;
                newVertices.Add(midpoint);
                cache[edgeKey] = midpointIndex;

                return midpointIndex;
            }
            return new List<object>(){mesh};
        }

        private static List<object> ExtrudeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Extrude calculation");
            return new List<object>();
        }

        private static List<object> SmoothCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;

            if (mesh == null)
            {
                Debug.LogWarning("SmoothCalc: mesh is null.");
                return input;
            }

            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int[] triangles = mesh.triangles;

            Dictionary<int, List<int>> vertexToAdjacentVertices = new Dictionary<int, List<int>>();

            for (int i = 0; i < triangles.Length; i += 3)
            {
                int v0 = triangles[i];
                int v1 = triangles[i + 1];
                int v2 = triangles[i + 2];

                if (!vertexToAdjacentVertices.ContainsKey(v0)) vertexToAdjacentVertices[v0] = new List<int>();
                if (!vertexToAdjacentVertices.ContainsKey(v1)) vertexToAdjacentVertices[v1] = new List<int>();
                if (!vertexToAdjacentVertices.ContainsKey(v2)) vertexToAdjacentVertices[v2] = new List<int>();

                vertexToAdjacentVertices[v0].Add(v1);
                vertexToAdjacentVertices[v0].Add(v2);
                vertexToAdjacentVertices[v1].Add(v0);
                vertexToAdjacentVertices[v1].Add(v2);
                vertexToAdjacentVertices[v2].Add(v0);
                vertexToAdjacentVertices[v2].Add(v1);
            }

            Vector3[] smoothedVertices = new Vector3[vertices.Length];

            for (int i = 0; i < vertices.Length; i++)
            {
                if (vertexToAdjacentVertices.TryGetValue(i, out List<int> adjacentVertices))
                {
                    Vector3 averagePosition = vertices[i];
                    foreach (int adjacentIndex in adjacentVertices)
                    {
                        averagePosition += vertices[adjacentIndex];
                    }
                    averagePosition /= (adjacentVertices.Count + 1);
                    smoothedVertices[i] = averagePosition;
                }
                else
                {
                    smoothedVertices[i] = vertices[i];
                }
            }

            mesh.vertices = smoothedVertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return new List<object>() { mesh };
        }

        private static List<object> MergeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Debug.Log("Merge calculation");
            return new List<object>();
        }

        private static List<object> MergeVertsByDistanceCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;
            float dist = (float)input[1];

            if (mesh == null)
            {
                Debug.LogWarning("MergeVertsByDistanceCalc: mesh is null.");
                return new List<object>();
            }

            Vector3[] vertices = mesh.vertices;
            List<Vector3> uniqueVertices = new List<Vector3>();
            Dictionary<int, int> vertexMapping = new Dictionary<int, int>();

            for (int i = 0; i < vertices.Length; i++)
            {
                bool merged = false;
                for (int j = 0; j < uniqueVertices.Count; j++)
                {
                    if (Vector3.Distance(vertices[i], uniqueVertices[j]) < dist)
                    {
                        vertexMapping[i] = j;
                        merged = true;
                        break;
                    }
                }

                if (!merged)
                {
                    vertexMapping[i] = uniqueVertices.Count;
                    uniqueVertices.Add(vertices[i]);
                }
            }

            List<int> newTriangles = new List<int>();
            int[] triangles = mesh.triangles;

            for (int i = 0; i < triangles.Length; i++)
            {
                newTriangles.Add(vertexMapping[triangles[i]]);
            }

            mesh.vertices = uniqueVertices.ToArray();
            mesh.triangles = newTriangles.ToArray();
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();

            return new List<object>() { mesh };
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
            Mesh mesh = input[0] as Mesh;
            Mesh target = input[1] as Mesh;
            float ratio = (float)input[2];

            if (mesh == null || target == null)
            {
                Debug.LogWarning("InflateToMeshCalc: mesh or target is null.");
                return new List<object>(){mesh};
            }

            if (mesh.vertexCount != target.vertexCount)
            {
                Debug.LogWarning("InflateToMeshCalc: mesh and target must have the same number of vertices.");
                return new List<object>(){mesh};
            }

            Vector3[] meshVertices = mesh.vertices;
            Vector3[] targetVertices = target.vertices;

            for (int i = 0; i < meshVertices.Length; i++)
            {
                meshVertices[i] = Vector3.Lerp(meshVertices[i], targetVertices[i], ratio);
            }

            mesh.vertices = meshVertices;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();



            return new List<object>() {mesh};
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
            Mesh mesh = input[0] as Mesh;
            if (mesh != null)
            {
                Vector2[] uvs = mesh.uv;
                for (int i = 0; i < uvs.Length; i++)
                {
                    uvs[i] = new Vector2(uvs[i].y, uvs[i].x);
                }
                mesh.uv = uvs;
            }
            return new List<object>(){mesh};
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

        private static List<object> PlaceAlongVector3ListWithRepeatAndStretchCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            List<Vector3> vector3List = input[0] as List<Vector3>;
            GameObject gameObject = input[1] as GameObject;
            GameObject parent = input[2] as GameObject;

            if (vector3List == null || gameObject == null || parent == null)
            {
                Debug.LogWarning("PlaceAlongVector3ListCalc: One or more inputs are null.");
                return new List<object>() { parent };
            }

            for (int i = 0; i < vector3List.Count - 1; i++)
            {
                Vector3 start = vector3List[i];
                Vector3 end = vector3List[i + 1];
                float distance = Vector3.Distance(start, end);
                float objectLength = gameObject.GetComponent<Renderer>().bounds.size.z;
                int count = Mathf.FloorToInt(distance / objectLength);

                if (count == 0)
                {
                    GameObject stretchedInstance = GameObject.Instantiate(gameObject, start, Quaternion.identity, parent.transform);
                    stretchedInstance.transform.LookAt(end);
                    stretchedInstance.transform.localScale = new Vector3(
                        stretchedInstance.transform.localScale.x,
                        stretchedInstance.transform.localScale.y,
                        distance / objectLength
                    );
                }
                else
                {
                    Vector3 direction = (end - start).normalized;
                    for (int j = 0; j <= count; j++)
                    {
                        Vector3 position = Vector3.Lerp(start, end, (float)j / count);
                        GameObject stretchedInstance = GameObject.Instantiate(gameObject, position, Quaternion.identity, parent.transform);
                        stretchedInstance.transform.LookAt(position + direction);
                        stretchedInstance.transform.localScale = new Vector3(
                            stretchedInstance.transform.localScale.x,
                            stretchedInstance.transform.localScale.y,
                            distance / (objectLength * count)
                        );
                    }
                }
            }

            return new List<object>(){parent};
        }

        private static List<object> PlaceAlongVector3ListWithStretchCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            List<Vector3> vector3List = input[0] as List<Vector3>;
            GameObject gameObject = input[1] as GameObject;
            GameObject parent = input[2] as GameObject;

            if (vector3List == null || gameObject == null || parent == null)
            {
                Debug.LogWarning("PlaceAlongVector3ListCalc: One or more inputs are null.");
                return new List<object>(){parent};
            }

            for (int i = 0; i < vector3List.Count - 1; i++)
            {
                Vector3 start = vector3List[i];
                Vector3 end = vector3List[i + 1];
                Vector3 direction = (end - start).normalized;
                float distance = Vector3.Distance(start, end);

                GameObject instance = GameObject.Instantiate(gameObject, start, Quaternion.identity, parent.transform);
                instance.transform.LookAt(end);
                instance.transform.localScale = new Vector3(
                    instance.transform.localScale.x,
                    instance.transform.localScale.y,
                    distance
                );
            }

            return new List<object>(){parent};
        }

        private static List<object> PlaceAlongVector3ListCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            List<Vector3> vector3List = input[0] as List<Vector3>;
            GameObject gameObject = input[1] as GameObject;
            GameObject parent = input[2] as GameObject;

            if (vector3List == null || gameObject == null || parent == null)
            {
                Debug.LogWarning("PlaceAlongVector3ListCalc: One or more inputs are null.");
                return new List<object>() { parent };
            }

            for (int i = 0; i < vector3List.Count - 1; i++)
            {
                Vector3 start = vector3List[i];
                Vector3 end = vector3List[i + 1];
                float distance = Vector3.Distance(start, end);
                float objectLength = gameObject.GetComponent<Renderer>().bounds.size.z;
                int count = Mathf.FloorToInt(distance / objectLength);

                if (count == 0)
                {
                    GameObject stretchedInstance = GameObject.Instantiate(gameObject, start, Quaternion.identity, parent.transform);
                    stretchedInstance.transform.LookAt(end);
                }
                else
                {
                    Vector3 direction = (end - start).normalized;
                    for (int j = 0; j <= count; j++)
                    {
                        Vector3 position = Vector3.Lerp(start, end, (float)j / count);
                        GameObject instance = GameObject.Instantiate(gameObject, position, Quaternion.identity, parent.transform);
                        instance.transform.LookAt(position + direction);
                    }
                }
            }

            return new List<object>(){parent};
        }

        private static List<object> PlaceToVector3ListCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            List<Vector3> vector3List = input[0] as List<Vector3>;
            GameObject gameObject = input[1] as GameObject;
            GameObject parent = input[2] as GameObject;
            bool rotate = (bool)input[3];

            if (vector3List == null || gameObject == null || parent == null)
            {
                Debug.LogWarning("PlaceAlongVector3ListCalc: One or more inputs are null.");
                return new List<object>(){parent};
            }

            foreach (Vector3 position in vector3List)
            {
                GameObject instance = GameObject.Instantiate(gameObject, position, Quaternion.identity, parent.transform);
                if (rotate)
                {
                    instance.transform.LookAt(position + Vector3.forward);
                }
            }

            return new List<object>(){parent};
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

        private static List<object> DistanceCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Vector3 a = (Vector3)input[0];
            Vector3 b = (Vector3)input[1];
            float distance = Vector3.Distance(a, b);
            return new List<object> { distance };
        }

        private static List<object> BoundingBoxSizeCalc(List<object> input, Dictionary<string, object> cachedNewVars, string nodeID){
            Mesh mesh = input[0] as Mesh;
            if (mesh != null)
            {
                Vector3 min = mesh.bounds.min;
                Vector3 max = mesh.bounds.max;
                Vector3 size = max - min;
                return new List<object> { size };
            }
            return new List<object>(){Vector3.zero};
        }

    }


}

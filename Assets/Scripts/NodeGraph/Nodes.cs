// using UnityEngine;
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
        // OPERATORS
        MaxNode,
        MinNode,
        AddNode,
        AverageNode,
        SubtractNode,
        SumNode,
        MultiplyNode,
        DivideNode,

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
        Invalid // Only use it in 
    }

    public class NodeAttributes{
        public string type; // (primitive, converter, modifier, operator)
        public string name;
        public string helpMessage = "DEFAULT HELP MESSAGE";
        public List<PortType> inputPorts;
        public List<PortType> outputPorts;
        public Func<List<object>, List<object>> Calculate = null;

    }

    public class StaticNodeData {
        private static Dictionary<NodeType, NodeAttributes> nodeTypeInformation_;
        public static Dictionary<NodeType, NodeAttributes> GetNodeInformations()
        {
            if (nodeTypeInformation_ == null)
            {
                nodeTypeInformation_ = new Dictionary<NodeType, NodeAttributes>
                {
                    { NodeType.InputNode, new NodeAttributes { type = "", name = "InputNode", helpMessage = "Input variables: add input ports with the toolbar button and set them in the Inspector", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){} } },
                    { NodeType.OutputNode, new NodeAttributes { type = "", name = "OutputNode", helpMessage = "Connect nodes to evaluate them and their children", inputPorts = new List<PortType>(){PortType.Any}, outputPorts = new List<PortType>() } },
                    // PRIMITIVES
                    { NodeType.PlaneNode, new NodeAttributes { type = "Primitive", name = "PlaneNode", helpMessage = "Plane Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc} },
                    { NodeType.CubeNode, new NodeAttributes { type = "Primitive", name = "CubeNode", helpMessage = "Cube Mesh", inputPorts = new List<PortType>(){}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc} },
                    { NodeType.SphereNode, new NodeAttributes { type = "Primitive", name = "SphereNode", helpMessage = "Sphere Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc }},
                    { NodeType.CylinderNode, new NodeAttributes { type = "Primitive", name = "CylinderNode", helpMessage = "Cylinder Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc }},
                    { NodeType.CapsuleNode, new NodeAttributes { type = "Primitive", name = "CapsuleNode", helpMessage = "Capsule Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc }},
                    { NodeType.TorusNode, new NodeAttributes { type = "Primitive", name = "TorusNode", helpMessage = "Torus Mesh", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc }},
                    { NodeType.TextureNode, new NodeAttributes { type = "Primitive", name = "TextureNode", helpMessage = "Texture Map", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Texture}, Calculate = defaultCalc } },
                    { NodeType.WhiteNoiseNode, new NodeAttributes { type = "Primitive", name = "WhiteNoiseNode", helpMessage = "White Noise Texture", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Texture}, Calculate = defaultCalc} },
                    { NodeType.ConstantNode, new NodeAttributes { type = "Primitive", name = "ConstantNode", helpMessage = "Integer variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Int}, Calculate = defaultCalc } },
                    { NodeType.Vector2Node, new NodeAttributes { type = "Primitive", name = "Vector2Node", helpMessage = "Vector2 (float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Vector2}, Calculate = defaultCalc } },
                    { NodeType.Vector3Node, new NodeAttributes { type = "Primitive", name = "Vector3Node", helpMessage = "Vector3 (float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Vector3}, Calculate = defaultCalc } },
                    { NodeType.Vector4Node, new NodeAttributes { type = "Primitive", name = "Vector4Node", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Vector4}, Calculate = defaultCalc } },
                    // CONVERTERS
                    { NodeType.TransformToGameObjectNode, new NodeAttributes { type = "Converter", name = "TransformToGameObjectNode", helpMessage = "Get GameObject of Transform", inputPorts = new List<PortType>(){PortType.Transform}, outputPorts = new List<PortType>(){PortType.GameObject}, Calculate = defaultCalc} },
                    { NodeType.GameObjectToTransformNode, new NodeAttributes { type = "Converter", name = "GameObjectToTransformNode", helpMessage = "Get Transform of GameObject", inputPorts = new List<PortType>(){PortType.GameObject}, outputPorts = new List<PortType>(){PortType.Transform}, Calculate = defaultCalc} },
                    { NodeType.MeshToSubMeshNode, new NodeAttributes { type = "Converter", name = "MeshToSubMeshNode", helpMessage = "Convert Mesh to Submesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.SubMesh}, Calculate = defaultCalc} },
                    { NodeType.SubMeshToMeshNode, new NodeAttributes { type = "Converter", name = "SubMeshToMeshNode", helpMessage = "Convert Submesh to Mesh", inputPorts = new List<PortType>(){PortType.SubMesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc} },
                    // MODIFIERS
                    { NodeType.SubdivideNode, new NodeAttributes { type = "Modifier", name = "SubdivideNode", helpMessage = "Subdivide the mesh", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc } },
                    { NodeType.ExtrudeNode, new NodeAttributes { type = "Modifier", name = "ExtrudeNode", helpMessage = "Extrude faces (selected by SubMesh) of mesh (Mesh) by fixed units (Float)", inputPorts = new List<PortType>(){PortType.Mesh, PortType.SubMesh, PortType.Float}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = defaultCalc } },
                    { NodeType.BevelNode, new NodeAttributes { type = "Modifier", name = "BevelNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.SmoothNode, new NodeAttributes { type = "Modifier", name = "SmoothNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.MergeNode, new NodeAttributes { type = "Modifier", name = "MergeNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.MergeVertsByDistanceNode, new NodeAttributes { type = "Modifier", name = "MergeVertsByDistanceNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.SubtractMeshNode, new NodeAttributes { type = "Modifier", name = "SubtractMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.UnionMeshNode, new NodeAttributes { type = "Modifier", name = "UnionMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.IntersectMeshNode, new NodeAttributes { type = "Modifier", name = "IntersectMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.InflateToMeshNode, new NodeAttributes { type = "Modifier", name = "InflateToMeshNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.UVfromViewNode, new NodeAttributes { type = "Modifier", name = "UVfromViewNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.UVScaleNode, new NodeAttributes { type = "Modifier", name = "UVScaleNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.UVOffsetNode, new NodeAttributes { type = "Modifier", name = "UVOffsetNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.UVRotateNode, new NodeAttributes { type = "Modifier", name = "UVRotateNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.UVFlipNode, new NodeAttributes { type = "Modifier", name = "UVFlipNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.InstantiateNode, new NodeAttributes { type = "Modifier", name = "InstantiateNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.MeshToPointsInstantiateNode, new NodeAttributes { type = "Modifier", name = "MeshToPointsInstantiateNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.RaycastHitPositionNode, new NodeAttributes { type = "Modifier", name = "RaycastHitPositionNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    // OPERATORS
                    { NodeType.MaxNode, new NodeAttributes { type = "Operator", name = "MaxNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.MinNode, new NodeAttributes { type = "Operator", name = "MinNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.AddNode, new NodeAttributes { type = "Operator", name = "AddNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.AverageNode, new NodeAttributes { type = "Operator", name = "AverageNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.SubtractNode, new NodeAttributes { type = "Operator", name = "SubtractNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.SumNode, new NodeAttributes { type = "Operator", name = "SumNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.MultiplyNode, new NodeAttributes { type = "Operator", name = "MultiplyNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
                    { NodeType.DivideNode, new NodeAttributes { type = "Operator", name = "DivideNode", helpMessage = "Vector4 (float-float-float-float) variable", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(), Calculate = defaultCalc } },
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

        private static List<object> defaultCalc(List<object> input){
            Debug.Log("Default calculation");
            return new List<object>();
        }

    }


}

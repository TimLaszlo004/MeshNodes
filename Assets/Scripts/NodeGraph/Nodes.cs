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
                    { NodeType.InputNode, new NodeAttributes { type = "", name = "InputNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>(){PortType.Any} } },
                    { NodeType.OutputNode, new NodeAttributes { type = "", name = "OutputNode", inputPorts = new List<PortType>(){PortType.Any}, outputPorts = new List<PortType>() } },
                    // PRIMITIVES
                    { NodeType.PlaneNode, new NodeAttributes { type = "Primitive", name = "PlaneNode", helpMessage = "Plane Mesh (4 verts)", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.CubeNode, new NodeAttributes { type = "Primitive", name = "CubeNode", helpMessage = "Cube Mesh (8 verts)", inputPorts = new List<PortType>(){}, outputPorts = new List<PortType>(){PortType.Mesh}, Calculate = (input) => {Debug.Log("MESHNODE CALC"); return new List<object>(){2.0f};} } },
                    { NodeType.SphereNode, new NodeAttributes { type = "Primitive", name = "SphereNode", inputPorts = new List<PortType>(){PortType.Mesh}, outputPorts = new List<PortType>(), Calculate = demo  }},
                    { NodeType.CylinderNode, new NodeAttributes { type = "Primitive", name = "CylinderNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.CapsuleNode, new NodeAttributes { type = "Primitive", name = "CapsuleNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.TorusNode, new NodeAttributes { type = "Primitive", name = "TorusNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.TextureNode, new NodeAttributes { type = "Primitive", name = "TextureNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.WhiteNoiseNode, new NodeAttributes { type = "Primitive", name = "WhiteNoiseNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.ConstantNode, new NodeAttributes { type = "Primitive", name = "ConstantNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.Vector2Node, new NodeAttributes { type = "Primitive", name = "Vector2Node", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.Vector3Node, new NodeAttributes { type = "Primitive", name = "Vector3Node", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.Vector4Node, new NodeAttributes { type = "Primitive", name = "Vector4Node", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    // CONVERTERS
                    { NodeType.TransformToGameObjectNode, new NodeAttributes { type = "Converter", name = "TransformToGameObjectNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.GameObjectToTransformNode, new NodeAttributes { type = "Converter", name = "GameObjectToTransformNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.MeshToSubMeshNode, new NodeAttributes { type = "Converter", name = "MeshToSubMeshNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.SubMeshToMeshNode, new NodeAttributes { type = "Converter", name = "SubMeshToMeshNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    // MODIFIERS
                    { NodeType.SubdivideNode, new NodeAttributes { type = "Modifier", name = "SubdivideNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.ExtrudeNode, new NodeAttributes { type = "Modifier", name = "ExtrudeNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.BevelNode, new NodeAttributes { type = "Modifier", name = "BevelNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.SmoothNode, new NodeAttributes { type = "Modifier", name = "SmoothNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.MergeNode, new NodeAttributes { type = "Modifier", name = "MergeNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.MergeVertsByDistanceNode, new NodeAttributes { type = "Modifier", name = "MergeVertsByDistanceNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.SubtractMeshNode, new NodeAttributes { type = "Modifier", name = "SubtractMeshNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.UnionMeshNode, new NodeAttributes { type = "Modifier", name = "UnionMeshNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.IntersectMeshNode, new NodeAttributes { type = "Modifier", name = "IntersectMeshNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.InflateToMeshNode, new NodeAttributes { type = "Modifier", name = "InflateToMeshNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.UVfromViewNode, new NodeAttributes { type = "Modifier", name = "UVfromViewNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.UVScaleNode, new NodeAttributes { type = "Modifier", name = "UVScaleNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.UVOffsetNode, new NodeAttributes { type = "Modifier", name = "UVOffsetNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.UVRotateNode, new NodeAttributes { type = "Modifier", name = "UVRotateNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.UVFlipNode, new NodeAttributes { type = "Modifier", name = "UVFlipNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.InstantiateNode, new NodeAttributes { type = "Modifier", name = "InstantiateNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.MeshToPointsInstantiateNode, new NodeAttributes { type = "Modifier", name = "MeshToPointsInstantiateNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.RaycastHitPositionNode, new NodeAttributes { type = "Modifier", name = "RaycastHitPositionNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    // OPERATORS
                    { NodeType.MaxNode, new NodeAttributes { type = "Operator", name = "MaxNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.MinNode, new NodeAttributes { type = "Operator", name = "MinNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.AddNode, new NodeAttributes { type = "Operator", name = "AddNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.AverageNode, new NodeAttributes { type = "Operator", name = "AverageNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.SubtractNode, new NodeAttributes { type = "Operator", name = "SubtractNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.SumNode, new NodeAttributes { type = "Operator", name = "SumNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.MultiplyNode, new NodeAttributes { type = "Operator", name = "MultiplyNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
                    { NodeType.DivideNode, new NodeAttributes { type = "Operator", name = "DivideNode", inputPorts = new List<PortType>(), outputPorts = new List<PortType>() } },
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

        private static List<object> demo(List<object> input){
            return new List<object>();
        }

    }


}

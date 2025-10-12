using UnityEngine;

namespace MeshNodes
{
    public static class Variables
    {
        public static class PrimitiveMeshes
        {
            public static Mesh Plane = Resources.GetBuiltinResource<Mesh>("Plane.fbx");
            public static Mesh Cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            public static Mesh Cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            public static Mesh Sphere = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            public static Mesh Capsule = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");

        }
        public static class PrimitiveTextures
        {
            public static Texture WhiteNoise = Resources.GetBuiltinResource<Texture>("Plane.png");
        }
    }
}

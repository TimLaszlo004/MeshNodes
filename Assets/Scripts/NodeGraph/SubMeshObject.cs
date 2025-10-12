using System.Collections.Generic;
using UnityEngine;

namespace MeshNodes
{
    public enum InitType{
         FromBlackWhiteTexture,
         FromColoredTexture,
         FromBlueRedTexture,
         EmptyTexture
    }
    [System.Serializable]
    public class SubMesh
    {
        public Dictionary<int, float> submesh { get; set;}

        public SubMesh()
        {
            submesh = new Dictionary<int, float>();
        }

        public SubMesh(Dictionary<int, float> initDict)
        {
            submesh = initDict;
        }

        public SubMesh(SubMesh other)
        {
            submesh = new Dictionary<int, float>(other.submesh);
        }

        public Dictionary<int, float> GetDict()
        {
            return submesh;
        }

        public void SetDict(Dictionary<int, float> newDict)
        {
            submesh = newDict;
        }
    }

    [CreateAssetMenu(fileName = "New SubMeshObject", menuName = "SubMesh object")]
    public class SubMeshObject : ScriptableObject
    {
         public Mesh mesh;
         // public Material material;
         public InitType initType;
         public Texture2D originTexture;
         public Texture2D appliedTexture;



        [System.Serializable]
        public struct PaintMark
        {
            public Vector3 position;
            public Color color;
        }

        public List<PaintMark> paintedPoints = new List<PaintMark>();
        public Dictionary<int, float> submesh = new Dictionary<int, float>();
    }
}

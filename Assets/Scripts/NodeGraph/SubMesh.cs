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

    [CreateAssetMenu(fileName = "New SubMesh", menuName = "SubMesh object")]
    public class SubMesh : ScriptableObject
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
    }
}

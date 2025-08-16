using System.Collections.Generic;
using UnityEngine;

namespace MeshNodes
{
    [CreateAssetMenu(fileName = "New SubMesh", menuName = "SubMesh object")]
    public class SubMesh : ScriptableObject
    {
         public List<int> indices = new List<int>();
         public List<float> weights = new List<float>();
         public Mesh mesh;
         public Material material;

        [System.Serializable]
        public struct PaintMark
        {
            public Vector3 position;
            public Color color;
        }

        public List<PaintMark> paintedPoints = new List<PaintMark>();
    }
}

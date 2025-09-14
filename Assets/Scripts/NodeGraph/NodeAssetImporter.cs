#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;
using UnityEditor;

namespace MeshNodes
{
    [UnityEditor.AssetImporters.ScriptedImporter(13, NodeAssetImporter.MeshNodesExtension)]
    public class NodeAssetImporter : UnityEditor.AssetImporters.ScriptedImporter
    {
        public const string MeshNodesExtension = "meshnodes";

        public override void OnImportAsset(UnityEditor.AssetImporters.AssetImportContext ctx)
        {
            List<Object> objectList = new List<Object>();
            ctx.GetObjects(objectList);


            var textGraph = File.ReadAllText(ctx.assetPath, Encoding.UTF8);
            NodeObject loadedGraphObject = AssetDatabase.LoadAssetAtPath<NodeObject>(ctx.assetPath);
            if (loadedGraphObject == null)
            {
                var graph = JsonUtility.FromJson<NodeObject>(textGraph);
                NodeObject nodeObject = ScriptableObject.CreateInstance<NodeObject>();
                nodeObject.Initialize(graph.GraphData);
                ctx.AddObjectToAsset("MainAsset", nodeObject);
                ctx.SetMainObject(nodeObject);
            }
            else
            {
                JsonUtility.FromJsonOverwrite(textGraph, loadedGraphObject.GraphData);
                ctx.AddObjectToAsset("MainAsset", loadedGraphObject);
                ctx.SetMainObject(loadedGraphObject);
            }
           AssetDatabase.SaveAssets();
           AssetDatabase.Refresh();
        }
    }
}
#endif

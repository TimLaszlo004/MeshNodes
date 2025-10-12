#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using UnityEditor.Experimental.UIElements;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace MeshNodes
{
    public class NodeEditorWindow : EditorWindow
    {
        private static NodeEditorWindow instance;
        [SerializeField]
        private NodeObject nodeObject_;

        private NodeVisualElement graphVisualElement_;
        [SerializeField] private string selectedGuid_;
        private bool isPollUpdateRegistered = false;

        private NodeVisualElement GraphVisualElement
        {
            get { return graphVisualElement_; }
            set
            {
                if (graphVisualElement_ != null)
                {
                    graphVisualElement_.RemoveFromHierarchy();
                }

                graphVisualElement_ = value;

                if (graphVisualElement_ != null)
                {
                    graphVisualElement_.showInProjectRequested += PingAsset;
                    graphVisualElement_.StretchToParentSize();
                    this.rootVisualElement.Add(graphVisualElement_);
                }
            }
        }

        public string SelectedGuid
        {
            get { return selectedGuid_; }
        }

        [InitializeOnLoadMethod]
        private static void OnEditorLoad()
        {
            // string path = EditorPrefs.GetString(LastGraphKey, string.Empty);
            // if (!string.IsNullOrEmpty(path))
            // {
            //     var graph = AssetDatabase.LoadAssetAtPath<NodeObject>(path);
            //     if (graph != null)
            //     {
            //         var window = GetWindow<GraphEditorWindow>("Graph Editor");
            //         window.OpenGraph(graph);
            //     }
            // }
        }

        public void Initialize(string guid, NodeObject nodeObject)
        {
            try
            {
                selectedGuid_ = guid;
                nodeObject_ = nodeObject;
                GraphVisualElement = new NodeVisualElement(this, nodeObject_);
                titleContent = new GUIContent(nodeObject_.name);
                Repaint();
                graphVisualElement_.FrameAll();
            }
            catch (Exception)
            {
                graphVisualElement_ = null;
                nodeObject_ = null;
                throw;
            }
        }

        void Refresh()
        {
            try
            {
                if (nodeObject_ == null)
                {
                    return;
                }
                GraphVisualElement = new NodeVisualElement(this, nodeObject_);
                titleContent = new GUIContent(nodeObject_.name);
                Repaint();
                graphVisualElement_.FrameAll();
            }
            catch (Exception)
            {
                graphVisualElement_ = null;
                nodeObject_ = null;
                throw;
            }
        }

        private void PollSelection(){
            graphVisualElement_?.CheckSelectionChanged();
        }

        private void OnEnable()
        {
            Refresh();
            if (isPollUpdateRegistered)
                return;
            EditorApplication.update += PollSelection;
            isPollUpdateRegistered = true;
        }

        private void OnDisable()
        {
            GraphVisualElement = null;
            EditorApplication.update -= PollSelection;
            isPollUpdateRegistered = false;
        }

        private void OnDestroy()
        {
            GraphVisualElement = null;
        }

        void Update()
        {
            if (GraphVisualElement == null || nodeObject_ == null)
                return;
            GraphVisualElement.HandleGraphChanges();
        }

        public void PingAsset()
        {
            if (selectedGuid_ != null)
            {
                var path = AssetDatabase.GUIDToAssetPath(selectedGuid_);
                var asset = AssetDatabase.LoadAssetAtPath<Object>(path);
                EditorGUIUtility.PingObject(asset);
            } else {
                Debug.LogWarning("Selected GUID is null, cannot ping asset.");
            }
        }

        public void UpdateAsset()
        {
            if (SelectedGuid != null && nodeObject_ != null)
            {
                var path = AssetDatabase.GUIDToAssetPath(SelectedGuid);
                if (string.IsNullOrEmpty(path) && nodeObject_.GraphData != null)
                    return;

                var importer = AssetImporter.GetAtPath(path) as NodeAssetImporter;
                if (importer == null)
                    return;

                File.WriteAllText(path, EditorJsonUtility.ToJson(nodeObject_.GraphData, true));
                importer.SaveAndReimport();
                AssetDatabase.ImportAsset(path);
            }
        }
    }
}
#endif

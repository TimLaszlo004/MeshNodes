#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace MeshNodes {
    [CustomEditor(typeof(SubMeshObject))]
    public class SubMeshEditor : Editor
    {
        private RenderTexture _rt;
        private Camera _cam;
        private GameObject _previewRoot;
        private GameObject _modelGO;
        private MeshCollider _collider;

        private VisualElement _root;
        private VisualElement _previewElement;

        // Orbit/zoom state
        private Vector2 _orbit = new Vector2(30f, 20f);
        private float _distance = 3f;
        private float _radius = 1f;
        private bool _dragging;

        private SubMeshObject Asset => (SubMeshObject)target;

        public override VisualElement CreateInspectorGUI()
        {
            _root = new VisualElement();
            // Add mesh field
            var meshProp = serializedObject.FindProperty("mesh");
            var meshField = new PropertyField(meshProp);
            meshField.Bind(serializedObject);
            _root.Add(meshField);

            var initProp = serializedObject.FindProperty("initType");
            var initField = new PropertyField(initProp);
            initField.Bind(serializedObject);
            _root.Add(initField);

            var originProp = serializedObject.FindProperty("originTexture");
            var originField = new PropertyField(originProp);
            originField.Bind(serializedObject);
            _root.Add(originField);

            // Preview panel
            _previewElement = new VisualElement();
            _previewElement.style.height = 480;
            _previewElement.style.marginTop = 8;
            _previewElement.style.borderBottomWidth = 1;
            _previewElement.style.borderTopWidth = 1;
            _previewElement.style.borderLeftWidth = 1;
            _previewElement.style.borderRightWidth = 1;
            _previewElement.style.borderBottomColor = Color.black;
            _previewElement.style.borderTopColor = Color.black;
            _previewElement.style.borderLeftColor = Color.black;
            _previewElement.style.borderRightColor = Color.black;
            _previewElement.style.backgroundColor = new Color(0.18f, 0.18f, 0.18f);
            _root.Add(_previewElement);

            SetupPreviewWorld();

            _previewElement.RegisterCallback<GeometryChangedEvent>(OnPreviewResized);
            _previewElement.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _previewElement.RegisterCallback<PointerUpEvent>(e => _dragging = false);
            _previewElement.RegisterCallback<PointerLeaveEvent>(e => _dragging = false);
            _previewElement.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _previewElement.RegisterCallback<WheelEvent>(OnWheel);

            // Painting
            _previewElement.RegisterCallback<PointerDownEvent>(OnPaintTry);

            // Update ~30 fps
            _root.schedule.Execute(UpdatePreview).Every(33);

            return _root;
        }

        private void SetupPreviewWorld()
        {
            // Camera
            var camGO = EditorUtility.CreateGameObjectWithHideFlags("Preview Camera",
                HideFlags.HideAndDontSave, typeof(Camera));
            _cam = camGO.GetComponent<Camera>();
            _cam.cameraType = CameraType.Preview;
            _cam.clearFlags = CameraClearFlags.Color;
            _cam.backgroundColor = new Color(0.25f, 0.25f, 0.28f);
            _cam.enabled = false;

            // Root + cube
            _previewRoot = EditorUtility.CreateGameObjectWithHideFlags("Preview Root", HideFlags.HideAndDontSave);
            _modelGO = EditorUtility.CreateGameObjectWithHideFlags("Cube",
                HideFlags.HideAndDontSave, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            _modelGO.transform.SetParent(_previewRoot.transform, false);

            var mf = _modelGO.GetComponent<MeshFilter>();
            var mr = _modelGO.GetComponent<MeshRenderer>();
            _collider = _modelGO.GetComponent<MeshCollider>();

            var subMeshObject = (SubMeshObject)target;
            mf.sharedMesh = subMeshObject.mesh;
            // Use a shared material (e.g., Default-SubMesh-Material) but assign a custom, non-persistent texture as its main texture.
            string[] guids = AssetDatabase.FindAssets("Default-SubMesh-Material t:Material");
            if (guids.Length > 0)
            {
                string matPath = AssetDatabase.GUIDToAssetPath(guids[0]);
                Material defaultMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                mr.sharedMaterial = defaultMat;

                mr.sharedMaterial.mainTexture = getUpdatedTexture();
            }
            else
            {
                Debug.LogWarning("Could not find Default-SubMesh-Material in project.");
            }
            _collider.sharedMesh = mf.sharedMesh;

            var bounds = mf.sharedMesh.bounds;
            _modelGO.transform.localPosition = -bounds.center;
            _radius = bounds.extents.magnitude;
            _distance = _radius * 2.5f;

            EnsureRenderTexture(256, 256);
        }

        private void EnsureRenderTexture(int w, int h)
        {
            if (_rt != null && _rt.width == w && _rt.height == h) return;

            if (_rt != null) { _rt.Release(); Object.DestroyImmediate(_rt); }
            _rt = new RenderTexture(w, h, 16) { name = "PreviewRT", antiAliasing = 2 };
            _cam.targetTexture = _rt;
            _previewElement.style.backgroundImage = Background.FromRenderTexture(_rt);
        }

        private void OnPreviewResized(GeometryChangedEvent evt)
        {
            EnsureRenderTexture(Mathf.CeilToInt(evt.newRect.width), Mathf.CeilToInt(evt.newRect.height));
        }

        private void OnPointerDown(PointerDownEvent e)
        {
            if (e.button == 0 && !e.shiftKey) // left click drag (orbit) only if Shift not held
            {
                _dragging = true;
                _previewElement.CaptureMouse();
                e.StopImmediatePropagation();
            }
        }

        private void OnPointerMove(PointerMoveEvent e)
        {
            if (!_dragging) return;
            _orbit.x += e.deltaPosition.x * 0.35f;
            _orbit.y += e.deltaPosition.y * 0.35f;
            _orbit.y = Mathf.Clamp(_orbit.y, -89f, 89f);
            e.StopImmediatePropagation();
        }

        private void OnWheel(WheelEvent e)
        {
            var zoomDelta = e.delta.y * 0.025f;
            var minDist = Mathf.Max(0.05f, _radius * 0.2f);
            var maxDist = Mathf.Max(minDist + 0.1f, _radius * 10f);
            _distance = Mathf.Clamp(_distance + zoomDelta, minDist, maxDist);
            e.StopImmediatePropagation();
        }

        private void OnPaintTry(PointerDownEvent e)
        {
            if (e.button != 0 || !e.shiftKey) return; // Only Shift + LMB paints

            var local = e.localPosition;
            var ray = _cam.ScreenPointToRay(new Vector3(local.x, _rt.height - local.y, 0));

            if (_collider.Raycast(ray, out var hit, 100f))
            {
                Undo.RecordObject(Asset, "Paint Height Map");

                // var mesh = Asset.mesh;
                // if (mesh == null) return;

                // Vector3[] vertices = mesh.vertices;
                // int[] triangles = mesh.triangles;

                // // Find nearest vertex to hit point
                // int nearestVertex = -1;
                // float minDist = float.MaxValue;
                // for (int i = 0; i < vertices.Length; i++)
                // {
                //     float dist = Vector3.Distance(_modelGO.transform.TransformPoint(vertices[i]), hit.point);
                //     if (dist < minDist)
                //     {
                //         minDist = dist;
                //         nearestVertex = i;
                //     }
                // }

                // if (nearestVertex >= 0)
                // {
                //     // Store a weight value (0,1) to the touched vertex
                //     if (Asset.vertexWeights == null || Asset.vertexWeights.Length != vertices.Length)
                //         Asset.vertexWeights = new float[vertices.Length];

                //     // Increase weight, clamp to 1
                //     Asset.vertexWeights[nearestVertex] = Mathf.Clamp01(Asset.vertexWeights[nearestVertex] + 0.1f);

                //     // For visualization: color goes from blue (0) to red (1)
                //     float w = Asset.vertexWeights[nearestVertex];
                //     Color color = Color.Lerp(Color.blue, Color.red, w);

                //     Asset.paintedPoints.Add(new SubMesh.PaintMark
                //     {
                //         position = _modelGO.transform.TransformPoint(vertices[nearestVertex]),
                //         color = color
                //     });

                //     Debug.Log($"Painted vertex {nearestVertex} at {vertices[nearestVertex]} with weight {w}");
                //     EditorUtility.SetDirty(Asset);
                // }
            }
        }

        private void UpdatePreview()
        {
            // TODO: make paint effect and update list
            if (_cam == null || _rt == null) return;

            var yawPitch = Quaternion.Euler(_orbit.y, _orbit.x, 0f);
            var target = Vector3.zero;
            var camPos = target + yawPitch * (Vector3.back * _distance);
            _cam.transform.position = camPos;
            _cam.transform.rotation = Quaternion.LookRotation(target - camPos, Vector3.up);

            var r = Mathf.Max(0.1f, _radius);
            _cam.nearClipPlane = Mathf.Max(0.01f, _distance - r * 3f);
            _cam.farClipPlane = _distance + r * 3f;
            _cam.fieldOfView = 30f;

            // Render base cube
            _cam.Render();

            // Overlay paint markers (in SceneGizmos style)
            Handles.SetCamera(_cam);
            // foreach (var mark in Asset.paintedPoints)
            // {
            //     Handles.color = Color.red;
            //     Handles.SphereHandleCap(0, mark.position, Quaternion.identity, 0.1f, EventType.Repaint);
            // }
        }

        private void OnEnable()
        {
            var asset = (SubMeshObject)target;
            string path = AssetDatabase.GetAssetPath(asset);
            string filename = System.IO.Path.GetFileNameWithoutExtension(path);

            if (asset.name != filename)
            {
                asset.name = filename;
                EditorUtility.SetDirty(asset);
            }
        }

        private void OnDisable()
        {
            if (_rt != null) { _rt.Release(); Object.DestroyImmediate(_rt); }
            if (_cam != null) Object.DestroyImmediate(_cam.gameObject);
            if (_previewRoot != null) Object.DestroyImmediate(_previewRoot);
        }

        private Texture2D getUpdatedTexture(){
            var subMeshObject = (SubMeshObject)target;
            // TODO: do not instantiate new texture
            if (subMeshObject.appliedTexture == null) {
                if (subMeshObject.originTexture != null) {
                    subMeshObject.appliedTexture = new Texture2D(subMeshObject.originTexture.width, subMeshObject.originTexture.height);
                }
                else {
                    subMeshObject.appliedTexture = new Texture2D(1024, 1024);
                }
            }
            subMeshObject.appliedTexture.filterMode = FilterMode.Point;
            subMeshObject.appliedTexture.wrapMode = TextureWrapMode.Clamp;
            subMeshObject.appliedTexture.SetPixels(new Color[subMeshObject.appliedTexture.width * subMeshObject.appliedTexture.height], 0);
            subMeshObject.appliedTexture.Apply();
            return subMeshObject.appliedTexture;
        }
    }
}
#endif

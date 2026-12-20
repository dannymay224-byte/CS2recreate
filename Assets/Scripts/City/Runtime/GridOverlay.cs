using UnityEngine;
using UnityEngine.Rendering;

namespace City.Runtime
{
    /// <summary>
    /// Сітка карти під курсором, видима лише під час будівництва.
    ///
    /// Меш будується один раз і далі тільки переставляється на кут клітинки під курсором,
    /// тому малювання сітки нічого не коштує кожен кадр.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class GridOverlay : MonoBehaviour
    {
        [SerializeField] CityGrid grid;
        [SerializeField] BuildingPlacer placer;
        [SerializeField] RoadBuildTool roadTool;

        [Header("Вигляд")]
        [Tooltip("Радіус сітки в клітинках. Сітка малюється кругом, а не квадратом: " +
                 "у квадрата видно різку рамку по краю.")]
        [SerializeField] int radius = 24;

        [SerializeField] Color lineColor = new Color(1f, 1f, 1f, 0.22f);

        [Tooltip("Підняття над площиною забудови. Без нього лінії тонуть у терейні.")]
        [SerializeField] float heightOffset = 0.05f;

        [Tooltip("Необовʼязково. Якщо порожньо, матеріал створюється в рантаймі.")]
        [SerializeField] Material lineMaterial;

        MeshRenderer _renderer;
        Transform _view;
        Vector2Int _cell;
        bool _hasCell;

        void Awake()
        {
            if (grid == null) grid = CityGrid.Instance != null ? CityGrid.Instance : FindObjectOfType<CityGrid>();
            if (placer == null) placer = BuildingPlacer.Instance != null ? BuildingPlacer.Instance : FindObjectOfType<BuildingPlacer>();
            if (roadTool == null) roadTool = FindObjectOfType<RoadBuildTool>();

            Build();
        }

        void Build()
        {
            float cell = grid != null ? grid.CellSize : 2f;
            int r = Mathf.Max(1, radius);

            var go = new GameObject("GridOverlay");
            go.transform.SetParent(transform, false);
            _view = go.transform;

            var filter = go.AddComponent<MeshFilter>();
            _renderer = go.AddComponent<MeshRenderer>();

            filter.sharedMesh = BuildMesh(r, cell);
            _renderer.sharedMaterial = lineMaterial != null ? lineMaterial : CreateMaterial();
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _renderer.enabled = false;
        }

        /// <summary>
        /// Меш із топологією Lines: кожна пара вершин це один відрізок.
        /// Довжина відрізка обрізається по колу, через це сітка згасає рівним кругом.
        /// </summary>
        static Mesh BuildMesh(int r, float cell)
        {
            var verts = new System.Collections.Generic.List<Vector3>();
            var idx = new System.Collections.Generic.List<int>();

            for (int i = -r; i <= r; i++)
            {
                float half = Mathf.Sqrt(Mathf.Max(0f, r * r - i * i)) * cell;
                if (half <= 0f) continue;

                float a = i * cell;

                idx.Add(verts.Count); verts.Add(new Vector3(a, 0f, -half));
                idx.Add(verts.Count); verts.Add(new Vector3(a, 0f, half));

                idx.Add(verts.Count); verts.Add(new Vector3(-half, 0f, a));
                idx.Add(verts.Count); verts.Add(new Vector3(half, 0f, a));
            }

            var mesh = new Mesh { name = "GridOverlay" };
            mesh.SetVertices(verts);
            mesh.SetIndices(idx, MeshTopology.Lines, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        Material CreateMaterial()
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");

            var m = new Material(shader) { name = "GridOverlay (runtime)" };

            // URP/Unlit за замовчуванням непрозорий, прозорість вмикається вручну.
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;

            m.SetColor("_BaseColor", lineColor);
            m.SetColor("_Color", lineColor);
            return m;
        }

        void Update()
        {
            if (_renderer == null || grid == null) return;

            if (!IsBuilding())
            {
                _renderer.enabled = false;
                _hasCell = false;
                return;
            }

            if (grid.TryGetCellUnderPointer(out var cell, out _))
            {
                // Переставляємо лише коли курсор перейшов у сусідню клітинку:
                // інакше сітка смикається в межах однієї клітинки.
                if (!_hasCell || cell != _cell)
                {
                    _cell = cell;
                    _hasCell = true;
                    _view.position = CornerOf(cell);
                }
            }

            _renderer.enabled = _hasCell;
        }

        /// <summary>Кут клітинки, щоб лінії сітки збігалися з межами клітинок, а не з їх центрами.</summary>
        Vector3 CornerOf(Vector2Int cell)
        {
            var p = grid.CellCenterFlat(cell);
            p.x -= grid.CellSize * 0.5f;
            p.z -= grid.CellSize * 0.5f;
            p.y = grid.BuildHeight + heightOffset;
            return p;
        }

        bool IsBuilding()
        {
            if (placer != null && placer.HasSelection) return true;
            if (roadTool != null && roadTool.Active && roadTool.isActiveAndEnabled) return true;
            return false;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace City.Runtime
{
    /// <summary>
    /// Підсвітка футпринта по клітинках: вільні зелені, зайняті червоні.
    ///
    /// Привид будівлі показує лише загальний вердикт, тому коли будівля займає шість клітинок,
    /// а заважає одна, гравець не бачить яка саме.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public class PlacementCellsView : MonoBehaviour
    {
        [SerializeField] CityGrid grid;
        [SerializeField] BuildingPlacer placer;

        [Header("Вигляд")]
        [SerializeField] Color freeColor = new Color(0.25f, 1f, 0.45f, 0.28f);
        [SerializeField] Color blockedColor = new Color(1f, 0.25f, 0.2f, 0.35f);

        [Tooltip("Яку частину клітинки заповнює квадрат. Менше одиниці, щоб між ними лишався просвіт.")]
        [Range(0.5f, 1f)]
        [SerializeField] float cellFill = 0.88f;

        [Tooltip("Підняття над площиною забудови. Трохи вище за сітку, щоб не блимало з нею.")]
        [SerializeField] float heightOffset = 0.07f;

        MeshRenderer _renderer;
        Mesh _mesh;

        readonly List<Vector3> _verts = new List<Vector3>();
        readonly List<int> _free = new List<int>();
        readonly List<int> _blocked = new List<int>();
        readonly List<bool> _state = new List<bool>();
        readonly List<bool> _prevState = new List<bool>();

        RectInt _prevFootprint;

        void Awake()
        {
            if (grid == null) grid = CityGrid.Instance != null ? CityGrid.Instance : FindObjectOfType<CityGrid>();
            if (placer == null) placer = BuildingPlacer.Instance != null ? BuildingPlacer.Instance : FindObjectOfType<BuildingPlacer>();

            var go = new GameObject("PlacementCells");
            go.transform.SetParent(transform, false);

            // Вершини рахуються у світових координатах, тому локальна система має збігатися зі світовою.
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.identity;

            _mesh = new Mesh { name = "PlacementCells" };
            _mesh.MarkDynamic();
            _mesh.subMeshCount = 2;

            go.AddComponent<MeshFilter>().sharedMesh = _mesh;

            _renderer = go.AddComponent<MeshRenderer>();
            _renderer.sharedMaterials = new[]
            {
                OverlayMaterial.Create(freeColor, "PlacementCells Free"),
                OverlayMaterial.Create(blockedColor, "PlacementCells Blocked"),
            };
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _renderer.enabled = false;
        }

        void LateUpdate()
        {
            if (_renderer == null || grid == null || placer == null) return;

            if (!placer.HasSelection)
            {
                _renderer.enabled = false;
                _prevFootprint = default;
                return;
            }

            var f = placer.LastCheck.Footprint;
            if (f.width <= 0 || f.height <= 0)
            {
                _renderer.enabled = false;
                return;
            }

            ReadState(f);

            // Меш перебудовується тільки коли щось справді змінилось: інакше це була б
            // перебудова геометрії щокадру заради однієї й тієї самої картинки.
            if (f.Equals(_prevFootprint) && SameAsPrevious())
            {
                _renderer.enabled = true;
                return;
            }

            Rebuild(f);

            _prevFootprint = f;
            _prevState.Clear();
            _prevState.AddRange(_state);
            _renderer.enabled = true;
        }

        void ReadState(RectInt f)
        {
            _state.Clear();

            for (int y = f.yMin; y < f.yMax; y++)
            for (int x = f.xMin; x < f.xMax; x++)
                _state.Add(placer.IsCellBuildable(new Vector2Int(x, y), placer.Selected));
        }

        bool SameAsPrevious()
        {
            if (_prevState.Count != _state.Count) return false;

            for (int i = 0; i < _state.Count; i++)
                if (_state[i] != _prevState[i])
                    return false;

            return true;
        }

        void Rebuild(RectInt f)
        {
            _verts.Clear();
            _free.Clear();
            _blocked.Clear();

            float cs = grid.CellSize;
            float half = cs * cellFill * 0.5f;
            float y = grid.BuildHeight + heightOffset;

            int i = 0;
            for (int cy = f.yMin; cy < f.yMax; cy++)
            for (int cx = f.xMin; cx < f.xMax; cx++, i++)
            {
                var c = grid.CellCenterFlat(new Vector2Int(cx, cy));
                c.y = y;

                int b = _verts.Count;
                _verts.Add(c + new Vector3(-half, 0f, -half));
                _verts.Add(c + new Vector3(-half, 0f, half));
                _verts.Add(c + new Vector3(half, 0f, half));
                _verts.Add(c + new Vector3(half, 0f, -half));

                var target = _state[i] ? _free : _blocked;
                target.Add(b); target.Add(b + 1); target.Add(b + 2);
                target.Add(b); target.Add(b + 2); target.Add(b + 3);
            }

            _mesh.Clear();
            _mesh.subMeshCount = 2;
            _mesh.SetVertices(_verts);
            _mesh.SetTriangles(_free, 0);
            _mesh.SetTriangles(_blocked, 1);
            _mesh.RecalculateBounds();
        }
    }
}

using City.Runtime;
using UnityEditor;
using UnityEngine;

namespace City.EditorTools
{
    [CustomEditor(typeof(BuildingDef))]
    public class BuildingDefEditor : UnityEditor.Editor
    {
        const string CellSizeKey = "City.BuildingDefEditor.CellSize";

        float _fallbackCellSize = 2f;

        void OnEnable()
        {
            _fallbackCellSize = EditorPrefs.GetFloat(CellSizeKey, 2f);
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var def = (BuildingDef)target;

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Підбір розміру", EditorStyles.boldLabel);

            float cellSize = ResolveCellSize();

            if (def.prefab == null)
            {
                EditorGUILayout.HelpBox("Признач префаб, і тут зʼявиться підказка з розміром.", MessageType.Info);
                return;
            }

            if (!TryMeasure(def.prefab, out var modelSize))
            {
                EditorGUILayout.HelpBox("У префабі немає жодного MeshRenderer, міряти нічого.", MessageType.Warning);
                return;
            }

            int suggestedX = Mathf.Max(1, Mathf.RoundToInt(modelSize.x / cellSize));
            int suggestedY = Mathf.Max(1, Mathf.RoundToInt(modelSize.z / cellSize));

            float currentX = def.size.x * cellSize;
            float currentY = def.size.y * cellSize;

            EditorGUILayout.LabelField("Модель", $"{modelSize.x:0.0} x {modelSize.z:0.0} м");
            EditorGUILayout.LabelField("Футпринт зараз", $"{def.size.x} x {def.size.y} клітинок  =  {currentX:0.0} x {currentY:0.0} м");
            EditorGUILayout.LabelField("Рекомендовано", $"{suggestedX} x {suggestedY} клітинок  =  {suggestedX * cellSize:0.0} x {suggestedY * cellSize:0.0} м");

            float errorX = Mathf.Abs(currentX - modelSize.x);
            float errorY = Mathf.Abs(currentY - modelSize.z);
            float worst = Mathf.Max(errorX, errorY);

            if (worst > cellSize * 0.75f)
            {
                EditorGUILayout.HelpBox(
                    $"Футпринт розходиться з моделлю на {worst:0.0} м. Будівля стоятиме з зазором або налізатиме на сусідів.",
                    MessageType.Warning);
            }

            using (new EditorGUI.DisabledScope(def.size.x == suggestedX && def.size.y == suggestedY))
            {
                if (GUILayout.Button($"Застосувати {suggestedX} x {suggestedY}"))
                {
                    Undo.RecordObject(def, "Set building size");
                    def.size = new Vector2Int(suggestedX, suggestedY);
                    EditorUtility.SetDirty(def);
                }
            }

            EditorGUILayout.HelpBox(
                "Щоб будівлі стояли щільніше, можна взяти на одну клітинку менше за рекомендацію: " +
                "краще легке перекриття моделей, ніж дірки між ними.", MessageType.None);
        }

        float ResolveCellSize()
        {
            var grid = FindObjectOfType<CityGrid>();

            if (grid != null)
            {
                EditorGUILayout.LabelField("Клітинка", $"{grid.CellSize:0.##} м  (з CityGrid у сцені)");
                return grid.CellSize;
            }

            EditorGUI.BeginChangeCheck();
            _fallbackCellSize = EditorGUILayout.FloatField("Клітинка, м", _fallbackCellSize);

            if (EditorGUI.EndChangeCheck())
            {
                _fallbackCellSize = Mathf.Max(0.01f, _fallbackCellSize);
                EditorPrefs.SetFloat(CellSizeKey, _fallbackCellSize);
            }

            EditorGUILayout.HelpBox("CityGrid у відкритій сцені не знайдено, розмір клітинки введено вручну.", MessageType.None);
            return _fallbackCellSize;
        }

        /// <summary>
        /// Міряє габарити моделі по мешах. Допоміжні обʼєкти на кшталт превʼю і зони
        /// пропускаються, інакше вони роздувають результат у кілька разів.
        /// </summary>
        static bool TryMeasure(GameObject prefab, out Vector3 size)
        {
            size = Vector3.zero;

            var renderers = prefab.GetComponentsInChildren<MeshRenderer>(true);
            bool any = false;
            Bounds bounds = default;

            foreach (var renderer in renderers)
            {
                if (IsHelper(renderer.transform)) continue;

                if (!any)
                {
                    bounds = renderer.bounds;
                    any = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            if (!any) return false;

            size = bounds.size;
            return true;
        }

        static bool IsHelper(Transform t)
        {
            for (var current = t; current != null; current = current.parent)
            {
                string name = current.name.ToLowerInvariant();

                if (name.Contains("preview") || name.Contains("zone") || name.Contains("ghost"))
                    return true;
            }

            return false;
        }
    }
}

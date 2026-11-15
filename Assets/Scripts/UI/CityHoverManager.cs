using TMPro;
using UnityEngine;

public class CityHoverManager : MonoBehaviour
{
    public LayerMask buildingLayer;
    public GameObject labelPanel;
    public TextMeshProUGUI labelName;
    [SerializeField] private RectTransform labelRect;
    [SerializeField] private Vector2 labelOffset = new Vector2(20f, -20f);

    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        PerformRayCast();
    }
    private void PerformRayCast()
    {

        if (_camera == null) _camera = Camera.main;
        if (_camera == null) return;

        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000, buildingLayer))
        {
            var building = hit.collider.GetComponentInParent<Building>();

            if (building != null && building.data != null)
            {
                labelPanel.SetActive(true);
                labelName.text = building.data.displayName;
                MoveLabel();
                return;
            }
        }

        labelPanel.SetActive(false);
    }

    void MoveLabel()
    {
        Vector2 pos = (Vector2)Input.mousePosition + labelOffset;
        float w = labelRect.rect.width;
        float h = labelRect.rect.height;
        if (pos.x + w > Screen.width)  pos.x = Input.mousePosition.x - w - labelOffset.x;
        if (pos.y + h > Screen.height) pos.y = Input.mousePosition.y - h - labelOffset.y;
        labelRect.anchoredPosition = pos - new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
    }

}

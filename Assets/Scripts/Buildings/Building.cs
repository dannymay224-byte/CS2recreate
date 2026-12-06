using System.Collections;
using System.Collections.Generic;
using City.Runtime;
using UnityEngine;

public abstract class Building : MonoBehaviour
{
    public BuildingDef data;
    public GameObject Preview;
    public bool IsBuilt;
    public bool CanInteract { get; private set; } = false;

    public Vector2Int RoadCell { get; private set; }
    public RectInt Footprint{get; set;}
    public bool RequiresRoad { get; private set; }

    public bool HasRoadAccess
    {
        get
        {
            if (!RequiresRoad) return true;
            if (RoadSystem.Instance == null) return false;

            return RoadSystem.Instance.Occupancy.Has(RoadCell);
        }
    }

    public void SetRoadAccess(bool found, Vector2Int roadCell, bool requiresRoad)
    {
        RequiresRoad = requiresRoad;
        RoadCell = found ? roadCell : RoadCell;
    }

    public virtual void OnBuild()
    {
        IsBuilt = true;

        if (Preview != null) Preview.SetActive(false);

        Invoke(nameof(SetInteract), 1f);
    }

    private void SetInteract()
    {
        CanInteract = true;
    }
    public virtual void OnDestroyBuild()
    {
        IsBuilt = false;

        if (data != null && EconomyManager.Instance != null)
            EconomyManager.Instance.AddMoney(0.3f * data.cost);

        Destroy(gameObject);
    }

}

using System;
using System.Collections;
using System.Collections.Generic;
using City.Core;
using City.Runtime;
using UnityEngine;
using TMPro;
public class HappinessSystem : MonoBehaviour
{
    private Building _building;
    public HouseBuilding houseBuilding;
    public int MaxNearbyBonus;
    private int residents; 
    private float income = 0f; 
    private float expenses = 0f;
    public int happiness;
    private int unemployed;
    public int nearbyRadius=4;
    public void Awake() 
    {
        houseBuilding = GetComponent<HouseBuilding>();
                                       
    }
    public void Start()
    {
        InvokeRepeating(nameof(CalculateHappiness), 0f, 5f);
        Debug.Log("TestValue");
        //HouseBuilding buildingScript = building as HouseBuilding;

    }

    private int CalcNotWorking()
    {
        return houseBuilding.Unemployed * -5;
    }
    private int NearestBonuses(int radius)
    {
        var buildingPlacer = BuildingPlacer.Instance;
        if (buildingPlacer == null || _building == null) return 0;
        var f = _building.Footprint;
        if (f.width<=0 || f.height<=0) return 0;
        var area=new RectInt(
            f.xMin-radius, 
            f.yMin-radius,
            f.width+radius*2,
            f.height+radius*2);
        var seen = new HashSet<PlacedBuilding>();
        int total = 0;
        for (int x = area.xMin; x < area.xMax; x++)
        {
            for (int y = area.yMin; y < area.yMax; y++)
            {
                var other = buildingPlacer.Buildings.At(new Vector2Int(x, y));

                if (other == null) continue;
                if (other.View == gameObject) continue;
                if(!seen.Add(other)) continue;

                var def = other.Def as BuildingDef;
                if (def != null) total += def.happinessBonus;
            }
        }
        return Math.Min(total, MaxNearbyBonus);
    }

    public int GetHappiness()
    {
        return happiness;
    }
    private void CalculateHappiness() 
    { 
        happiness = 100;
        if (!houseBuilding.HasRoadAccess)
        {
            happiness -= 40;
        }

        happiness -= CalcNotWorking();

        happiness += NearestBonuses(nearbyRadius);
        happiness = Mathf.Clamp(happiness, 0, 100);
        
    }
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        var grid = CityGrid.Instance;
        if (grid == null || _building == null) return;

        var f = _building.Footprint;
        if (f.width <= 0 || f.height <= 0) return;

        var area = new RectInt(
            f.xMin - nearbyRadius,
            f.yMin - nearbyRadius,
            f.width + nearbyRadius * 2,
            f.height + nearbyRadius * 2);

        Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.9f);
        Gizmos.DrawWireCube(
            grid.FootprintCenterOnPlane(area),
            new Vector3(area.width * grid.CellSize, 0.1f, area.height * grid.CellSize));
    }
#endif

}

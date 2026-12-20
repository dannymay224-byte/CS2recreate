using System;
using System.Collections.Generic;
using City.Core;
using UnityEngine;
using City.Runtime;
public class HouseBuilding : Building
{
    private HappinessSystem _happiness;
    public float MinSpeed = 0.2f;
    public float MaxSpeed = 2f;
    [Header("Жителі")]
    public int MaxLivingPeopleInHouse = 4;
    public float SpawnInterval = 15f;
    public Transform SpawnPoint;

    [Header("Економіка")]
    public float BuildCost = 500f;
    public float MaintenanceCost = 20f;
    public float TaxPerResident = 10f;
    public float DailyIncome { get; }
    public float DailyUpkeep { get; }
    public int Residents { get; private set; }
    public bool IsFull => Residents >= MaxLivingPeopleInHouse;

    public static int TotalResidents { get; private set; }
    public static event Action<int> OnPopulationChanged;

    private float _timer;
    [Header("Jobs")]
    public int JobSearchRadius = 12;
    private readonly List<WorkBuilding> _jobs = new List<WorkBuilding>();
    public int Employed => _jobs.Count;
    public int Unemployed => Mathf.Max(0, Residents - Employed);
    private void Awake()
    { 
        _happiness = GetComponent<HappinessSystem>();
    }
    
    private WorkBuilding FindFreeWorkplace(int radius)
    {
        var buildingPlacer = BuildingPlacer.Instance;
        if (buildingPlacer == null ) return null;
        var f = Footprint;
        if (f.width<=0 || f.height<=0) return null;
        var area=new RectInt(
            f.xMin-radius, 
            f.yMin-radius,
            f.width+radius*2,
            f.height+radius*2);
        int total = 0;
        for (int x = area.xMin; x < area.xMax; x++)
        {
            for (int y = area.yMin; y < area.yMax; y++)
            {
                var other = buildingPlacer.Buildings.At(new Vector2Int(x, y));
                if (other == null) continue;
                if (other.View == null) continue;
                var detection = other.View.GetComponent<WorkBuilding>();
                if (other.View == gameObject) continue;
                if(detection == null) continue;
                if (detection.FreeJobs == 0) continue;
                return detection;
            }
        }
        return null;
    }

    private void TryEmployResident()
    {
        var work =  FindFreeWorkplace(JobSearchRadius);
        if (work == null) return;
        if (work.TryTakeJob())
        {
            _jobs.Add(work);
        }
    }

    private void DropLostJobs()
    {
        for (int i = _jobs.Count - 1; i >= 0; i--)
        {
            if (_jobs[i] == null) _jobs.RemoveAt(i);
        }
    }

    private void ReleaseOneJob()
    {
        if (_jobs.Count == 0) return;

        int last = _jobs.Count - 1;
        var workplace = _jobs[last];
        _jobs.RemoveAt(last);

        if (workplace != null) workplace.ReleaseJob();
    }

    private void ReleaseAllJobs()
    {
        for (int i = 0; i < _jobs.Count; i++)
            if (_jobs[i] != null) _jobs[i].ReleaseJob();

        _jobs.Clear();
    }
    public override void OnBuild()
    {
        var lighting = LightingManager.Instance;
        if (lighting != null) lighting.OnEvening += ProcessDayEconomy;
        lighting.OnMorning += TryEmployResident;

        base.OnBuild();
    }

    private void Update()
    {
        if (!IsBuilt || IsFull) return;
        if (!HasRoadAccess) return;
        if (CityIsBroke()) return;
        _timer += Time.deltaTime * MoveInSpeed();
        if (_timer < SpawnInterval) return;
        _timer = 0f;
        
        AddResident();
    }

    private float MoveInSpeed()
    {
        if (_happiness == null) return MinSpeed;
        float happiness = _happiness.GetHappiness();
        float k = Mathf.Clamp01(happiness / 100f);
        return MinSpeed + k * (MaxSpeed - MinSpeed);
    }

    private bool CityIsBroke()
    {
        if (EconomyManager.Instance == null) return false;
        return EconomyManager.Instance.Money == 0f;
    }
    public bool AddResident()
    {
        if (IsFull) return false;

        Residents++;
        ChangePopulation(1);
        TryEmployResident();
        return true;
    }

    public bool RemoveResident()
    {
        if (Residents <= 0) return false;

        Residents--;
        ChangePopulation(-1);
        ReleaseOneJob();
        return true;
    }

    private void ProcessDayEconomy()
    {
        float income = HasRoadAccess ? Residents * TaxPerResident : 0f;
        float expenses = MaintenanceCost;

        if (EconomyManager.Instance != null)
            EconomyManager.Instance.AddMoney(income - expenses);
    }

    private static void ChangePopulation(int delta)
    {
        TotalResidents = Mathf.Max(0, TotalResidents + delta);
        OnPopulationChanged?.Invoke(TotalResidents);
    }

    private void OnDestroy()
    {
        if (Residents > 0) ChangePopulation(-Residents);

        var lighting = LightingManager.Instance;
        if (lighting == null) return;

        lighting.OnEvening -= ProcessDayEconomy;
        lighting.OnMorning -= TryEmployResident;
        ReleaseAllJobs();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        TotalResidents = 0;
        OnPopulationChanged = null;
    }
}

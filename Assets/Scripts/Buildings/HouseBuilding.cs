using System;
using UnityEngine;

public class HouseBuilding : Building
{
    [Header("Жителі")]
    public int MaxLivingPeopleInHouse = 4;
    public float SpawnInterval = 15f;
    public Transform SpawnPoint;

    [Header("Економіка")]
    public float BuildCost = 500f;
    public float MaintenanceCost = 20f;
    public float TaxPerResident = 10f;

    public int Residents { get; private set; }
    public bool IsFull => Residents >= MaxLivingPeopleInHouse;

    public static int TotalResidents { get; private set; }
    public static event Action<int> OnPopulationChanged;

    private float _timer;

    public override void OnBuild()
    {
        var lighting = LightingManager.Instance;
        if (lighting != null) lighting.OnEvening += ProcessDayEconomy;

        base.OnBuild();
    }

    private void Update()
    {
        if (!IsBuilt || IsFull) return;
        if (!HasRoadAccess) return;

        _timer += Time.deltaTime;
        if (_timer < SpawnInterval) return;

        _timer = 0f;
        AddResident();
    }

    public bool AddResident()
    {
        if (IsFull) return false;

        Residents++;
        ChangePopulation(1);
        return true;
    }

    public bool RemoveResident()
    {
        if (Residents <= 0) return false;

        Residents--;
        ChangePopulation(-1);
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
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        TotalResidents = 0;
        OnPopulationChanged = null;
    }
}

using UnityEngine;

public class WorkBuilding : Building
{
    [Header("Економіка")]
    public float BuildCost = 500f;
    public float MaintenanceCost = 15f;
    public float DailyIncome = 40f;
    public int JobSlots = 6;
    public int TakenJobs { get; private set; }
    public float DailyUpkeep { get; }
    public int FreeJobs => Mathf.Max(0, TakenJobs - JobSlots);

    public bool TryTakeJob()
    {
        if (TakenJobs >= JobSlots) return false;
        TakenJobs++;
        return true;
    }

    public void ReleaseJob()
    {
        TakenJobs--;
    }
    public override void OnBuild()
    {
        var lighting = LightingManager.Instance;
        if (lighting != null) lighting.OnEvening += ProcessDayEconomy;

        base.OnBuild();
    }

    private void ProcessDayEconomy()
    {
        float income = HasRoadAccess ? DailyIncome : 0f;

        if (EconomyManager.Instance != null)
            EconomyManager.Instance.AddMoney(income - MaintenanceCost);
    }

    private void OnDestroy()
    {
        var lighting = LightingManager.Instance;
        if (lighting == null) return;

        lighting.OnEvening -= ProcessDayEconomy;
    }
}

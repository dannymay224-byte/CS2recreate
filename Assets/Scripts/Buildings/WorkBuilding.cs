using UnityEngine;

public class WorkBuilding : Building
{
    [Header("Економіка")]
    public float BuildCost = 500f;
    public float MaintenanceCost = 15f;
    public float DailyIncome = 40f;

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

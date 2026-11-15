using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DecoreBuilding : Building
{

    public float BuildCost = 500f;
    public GameObject WorkZone;



    public void Start()
    {
        if (WorkZone != null)
            WorkZone.transform.localScale = new Vector3(0f, 0.1f, 0f);
    }

    public override void OnBuild()
    {
        if (WorkZone != null) WorkZone.SetActive(false);

        base.OnBuild();
    }

}

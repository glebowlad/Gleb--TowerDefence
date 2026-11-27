using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shop : MonoBehaviour
{




    public void BuyTurret()
    {
        Debug.Log("Купил турель");
        BuildManager.instance.SetTurretToBuild(BuildManager.instance.standardTurretPrefab);

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public GameObject standardTurretPrefab;
    public static BuildManager instance;
    private GameObject turretToBuild;
    void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("More than one BuildManager in scene!");
            return;
        }
        instance = this;

    }
    public void SetTurretToBuild(GameObject gun) {
        turretToBuild = gun; 
    }
   
   
    public GameObject GetTurretToBuild()
    {
        return turretToBuild;
    }

}

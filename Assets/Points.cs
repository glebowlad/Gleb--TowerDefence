using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Points : MonoBehaviour
{
    public static Transform[] points;
    
    void Awake()
    {
      points = GetComponentsInChildren<Transform>();
    }


}

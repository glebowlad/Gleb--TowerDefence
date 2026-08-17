using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 10;
    private Transform target;
    private int PointIndex = 0;


    void Start()
    {
        target = Points.points[PointIndex + 1];
    }
    private void Update()
    {
        Vector3 dir = target.position - transform.position;
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);
        if (Vector3.Distance(transform.position, target.position) <= 0.4f) {
            GetNextPoint();
        }
    }

    private void GetNextPoint()
    {if (PointIndex >= Points.points.Length - 1)
        {
            Destroy(gameObject);
            return;
        }


        PointIndex++;
        target = Points.points[PointIndex + 1];

    }
} 
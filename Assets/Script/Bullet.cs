using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Bullet : MonoBehaviour
{
    private Transform _target;
    public float speed = 70f;
    public float explodeRadius = 0f;

    public GameObject impactEffect;
    
public void Seek(Transform target)
    {
        _target = target;
    }
    void Update()
    {
        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }
        Vector3 dir = _target.position - transform.position;
        float distanceThisFrame = speed * Time.deltaTime;
        if (dir.magnitude <= distanceThisFrame)
        {
            HitTarget();
            return;
        }
        transform.Translate(dir.normalized * distanceThisFrame, Space.World);
    }
    void HitTarget()
    {
        if (explodeRadius > 0) {
            Explode();
        }
        else
         { Damage(_target); }
            Destroy(gameObject);
    }

    private void Damage(Transform enemy) { Destroy(enemy.gameObject); }

    

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explodeRadius);
        foreach (Collider collider in colliders)
        {
            if (collider.tag == "Enemy")
            {
                Damage(collider.transform);
            }
        }
    }
}

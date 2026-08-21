using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Transform enemyPrefab;
    public float timeBitwinWaves = 5f;
    public float counter = 2f;
    private int waveIndex = 0;

    // Update is called once per frame
    void Update()
    {
        if (counter <= 0)
        {
            counter = timeBitwinWaves;
            StartCoroutine(SpawnWave());


        }
        counter -=Time.deltaTime;

    }

    IEnumerator SpawnWave()
    {
        waveIndex++;
        for (int i = 0; i < waveIndex; i++)
        {



            SpawnEnemy();
            yield return  new WaitForSeconds(0.5f);
        }
    }

    void SpawnEnemy() {
        Instantiate(enemyPrefab, transform.position, transform.rotation);
        
    }
}   

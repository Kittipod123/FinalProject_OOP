using UnityEngine;
using System.Collections.Generic;
using System;
public class Monsters_Spawn : MonoBehaviour
{
    [System.Serializable ]
    public class wave
    {


        public GameObject enemyPrefeb;
        public float spawnTime;
        public float spawnInterval;
        public int enemiesPerWave;
        public int spawnEnemyCount;

    }

    public List<wave> waves;
    public int waveNumber;

     void Update()
    {
        waves[waveNumber].spawnTime += Time.deltaTime;
        if (waves[waveNumber].spawnTime >= waves[waveNumber].spawnInterval)
        {
            waves[waveNumber].spawnTime = 0;
            SpawnEnemy();
        }
        if (waves[waveNumber].spawnEnemyCount>= waves[waveNumber].enemiesPerWave)
        {
            waves[waveNumber].spawnEnemyCount = 0;
            if (waves[waveNumber].spawnInterval > 0.3f)
            {
                waves[waveNumber].spawnInterval *= 0.9f;
            }
            waveNumber++;
        }
        if (waveNumber>=waves.Count)
        {
            waveNumber = 0;
        }
    }

    
    private void SpawnEnemy() 
    {
        Instantiate(waves[waveNumber].enemyPrefeb, transform.position,transform.rotation);
        waves[waveNumber].spawnEnemyCount++;
    }
}

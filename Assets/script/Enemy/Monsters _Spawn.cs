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
    public Transform MinPos;
    public Transform MaxPos;

     void Update()
    {
        
            waves[waveNumber].spawnTime += Time.deltaTime;
            if (waves[waveNumber].spawnTime >= waves[waveNumber].spawnInterval)
            {
                waves[waveNumber].spawnTime = 0;
                SpawnEnemy();
            }
            if (waves[waveNumber].spawnEnemyCount >= waves[waveNumber].enemiesPerWave)
            {
                waves[waveNumber].spawnEnemyCount = 0;
                if (waves[waveNumber].spawnInterval > 0.3f)
                {
                    waves[waveNumber].spawnInterval *= 0.9f;
                }
                waveNumber++;
            }
            if (waveNumber >= waves.Count)
            {
                waveNumber = 0;
            }
        
    }

    
    private void SpawnEnemy() 
    {
        Instantiate(waves[waveNumber].enemyPrefeb, transform.position,transform.rotation);
        waves[waveNumber].spawnEnemyCount++;
    }
    private Vector2 RandomSpawnPoint() 
    {
        Vector2 spawnPoint;

        spawnPoint.x = UnityEngine.Random.Range(MinPos.position.x,MaxPos.position.x);
        if (UnityEngine.Random.Range(0f,1f)>0.5)
        {
            spawnPoint.x = UnityEngine.Random.Range(MinPos.position.x, MaxPos.position.x);
                if (UnityEngine.Random.Range(0f, 1f) > 0.5)
            {
                spawnPoint.y = MinPos.position.y;
            }
                else
            {
                spawnPoint.y = MaxPos.position.y;
            }
        }
        else
        {
            spawnPoint.y = (UnityEngine.Random.Range(MinPos.position.y,MaxPos.position.y ));
            if(UnityEngine.Random.Range(0.0f,1f)>0.5)
            {
                spawnPoint.x = MinPos.position.x;
            }
            else
            {
                spawnPoint.y = MaxPos.position.y ;
            }

        }
        spawnPoint.y = UnityEngine.Random.Range(MinPos.position.y,MaxPos.position.y);

        return spawnPoint;
    }
   
}

using UnityEngine;

public class Monsters_Spawn : MonoBehaviour
{
    public GameObject enemyPrefeb;
    private float spawnTime;
    public float spawnInterval;

    // Update is called once per frame
    void Update()
    {
        spawnTime += Time.deltaTime;
        if (spawnTime >= spawnInterval)
        {
            spawnTime = 0;
            SpawnEnemy();
        }
    }
    private void SpawnEnemy() 
    {
        Instantiate(enemyPrefeb,transform.position,transform.rotation);
    
    }
}

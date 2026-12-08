using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class ObjectSpawner : MonoBehaviour


{


    [SerializeField] private Transform minPOS;
    [SerializeField] private Transform maxpos;

    [SerializeField] private int waveNumber;
    [SerializeField] private List<Wave> waves;

    [System.Serializable]

    public class Wave
    {
        public GameObject prefab;
        public float spawnTimer;
        public float spawnInterval;

        public int objectsPerWave;
        public int spawnedObjectsCount;

    }
    // Update is called once per frame
    void Update()
    {
        waves[waveNumber].spawnTimer += Time.deltaTime;
        if (waves[waveNumber].spawnTimer >= waves[waveNumber].spawnInterval)
        {
            waves[waveNumber].spawnTimer = 0;
            SpawnObject();
        }
        if (waves[waveNumber].spawnedObjectsCount >= waves[waveNumber].objectsPerWave)
        {
            waves[waveNumber].spawnedObjectsCount = 0;
            waveNumber++;
            if(waveNumber >= waves.Count)
            {
                waveNumber = 0;
            }
        }
    }

    private void SpawnObject()
    {
        Instantiate(waves[waveNumber].prefab, RandomSpawnPoint(), transform.rotation);
        waves[waveNumber].spawnedObjectsCount++;
    }

    private Vector2 RandomSpawnPoint() {
        Vector2 spawnPoint;
        spawnPoint.x = minPOS.position.x;
        spawnPoint.y = Random.Range(minPOS.position.y, maxpos.position.y);

        return spawnPoint;
    }
}

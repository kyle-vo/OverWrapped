using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class HazardSpawner : MonoBehaviour
{
    public GameObject iciclePrefab;         // Assign your icicle prefab here
    public GameObject snowballPrefab;       // Assign your snowball prefab here
    public GameObject[] spawnPlanes;           // Assign your plane here
    public float spawnInterval;

    private List<float> spawnWidths;
    private List<float> spawnHeights;
    private List<Vector3> planePositions;         // Center position of the plane

    void Start()
    {
        spawnWidths = new List<float>();
        spawnHeights = new List<float>();
        planePositions = new List<Vector3>();
        
        foreach(GameObject spawnPlane  in spawnPlanes)
        {
            // Calculate plane dimensions and position
            Renderer planeRenderer = spawnPlane.GetComponent<Renderer>();

            // Use the full size of the plane
            spawnWidths.Add(planeRenderer.bounds.size.x);
            spawnHeights.Add(planeRenderer.bounds.size.z);
            planePositions.Add(spawnPlane.transform.position);
        }

        StartCoroutine(SpawnFreezeTiles());
    }

    IEnumerator SpawnFreezeTiles()
    {
        while (true)
        {
            // Generate random position within the full bounds
            GameObject hazard = (UnityEngine.Random.Range(0f, 1f) < 0.5f) ? iciclePrefab : snowballPrefab;
            int randInt = (int)UnityEngine.Random.Range(0, 5);
            int planeIndex = randInt switch
            {
                0 => 0, // 2/5 probability (2 values map to 0)
                1 => 0,
                2 => 1, // 1/5 probability (1 value maps to 1)
                3 => 2, // 2/5 probability (2 values map to 2)
                4 => 2,
                _ => throw new Exception("Unexpected value") // Just in case
            };

            float spawnWidth = spawnWidths[planeIndex];
            float spawnHeight = spawnHeights[planeIndex];
            Vector3 planePosition = planePositions[planeIndex];

            float randomX = UnityEngine.Random.Range(-spawnWidth / 2, spawnWidth / 2);
            float randomZ = UnityEngine.Random.Range(-spawnHeight / 2, spawnHeight / 2);
            Vector3 spawnPosition = new Vector3(randomX, 15f, randomZ) + planePosition;

            Instantiate(hazard, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}

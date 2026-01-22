using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowTileSpawner : MonoBehaviour
{
    public GameObject snowTilePrefab;     
    public GameObject spawnPlane;         
    public float spawnInterval = 5f;      
    public float spawnAreaMultiplier = 0.5f;  // Added spawn area multiplier

    private float spawnWidth;             // Changed to spawnWidth for consistency
    private float spawnHeight;            // Changed to spawnHeight for consistency
    private Vector3 planePosition;        

    void Start()
    {
        // Calculate plane dimensions and position
        Renderer planeRenderer = spawnPlane.GetComponent<Renderer>();
        
        // Reduce spawn area using multiplier
        spawnWidth = planeRenderer.bounds.size.x * spawnAreaMultiplier;
        spawnHeight = planeRenderer.bounds.size.z * spawnAreaMultiplier;
        planePosition = spawnPlane.transform.position;

        StartCoroutine(SpawnSnowTiles());
    }

    IEnumerator SpawnSnowTiles()
    {
        while (true)
        {
            // Generate random position within the reduced bounds
            float randomX = Random.Range(-spawnWidth / 2, spawnWidth / 2);
            float randomZ = Random.Range(-spawnHeight / 2, spawnHeight / 2);
            Vector3 spawnPosition = new Vector3(randomX, 0.01f, randomZ) + planePosition;

            Instantiate(snowTilePrefab, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}

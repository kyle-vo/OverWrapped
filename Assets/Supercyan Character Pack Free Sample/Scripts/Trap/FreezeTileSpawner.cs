using UnityEngine;
using System.Collections;
using Supercyan.FreeSample;

public class FreezeTileSpawner : MonoBehaviour
{
    public GameObject freezeTilePrefab;    // Assign your FreezeTile prefab here
    public GameObject spawnPlane;          // Assign your plane here
    public float spawnInterval = 3f;       
    public float spawnAreaMultiplier = 0.5f;  // Controls what percentage of the plane to use (0.5 = 50%)

    private float spawnWidth;              
    private float spawnHeight; 
    private Vector3 planePosition;         // Center position of the plane

     void Start()
    {
        // Calculate plane dimensions and position
        Renderer planeRenderer = spawnPlane.GetComponent<Renderer>();
        
        // Reduce the spawn area by multiplying with spawnAreaMultiplier
        spawnWidth = planeRenderer.bounds.size.x * spawnAreaMultiplier;
        spawnHeight = planeRenderer.bounds.size.z * spawnAreaMultiplier;
        planePosition = spawnPlane.transform.position;

        StartCoroutine(SpawnFreezeTiles());
    }

    IEnumerator SpawnFreezeTiles()
    {
        while (true)
        {
            // Generate random position within the reduced bounds
            float randomX = Random.Range(-spawnWidth / 2, spawnWidth / 2);
            float randomZ = Random.Range(-spawnHeight / 2, spawnHeight / 2);
            Vector3 spawnPosition = new Vector3(randomX, 0.01f, randomZ) + planePosition;

            Instantiate(freezeTilePrefab, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
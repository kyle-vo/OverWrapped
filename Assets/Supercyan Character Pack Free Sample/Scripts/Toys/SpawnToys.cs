using UnityEngine;

public class SpawnToys : MonoBehaviour {

    public GameObject objectToSpawn;        // The prefab to spawn
    public GameObject smokeEffect;          // The smoke to spawn
    public float spawnTime = 1f;             // Time it takes for a new object to spawn
    private float currentSpawnTime;          // Time left to spawn
    public Toy.ToyType toyType;              // The type of toy to spawn (Airplane, Car, Ship)
    public AudioClip spawnSound;  // The audio clip to play when spawning a toy
    private AudioSource audioSource;  // The AudioSource component to play the sound

    private void Start()
    {
        currentSpawnTime = spawnTime;
        audioSource = GetComponent<AudioSource>();  // Get the AudioSource component attached to the object
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();  // Add an AudioSource component if not already attached
        }
    }

    void Update() {

        if (transform.childCount == 0 && currentSpawnTime > 0.0f)
        {
            currentSpawnTime -= Time.deltaTime;
        }
        else if (transform.childCount == 1)
        {
            // Spawn Smoke
            GameObject smoke = Instantiate(smokeEffect, new Vector3(0, 0, 0), Quaternion.identity);
            smoke.transform.position = transform.position + new Vector3(0, 0.4f, 0);
            // Make the smoke face the camera
            smoke.transform.LookAt(Camera.main.transform);

            // Keep the smoke effect upright
            smoke.transform.rotation = Quaternion.Euler(0, smoke.transform.rotation.eulerAngles.y, 0);

            // Spawn the toy
            GameObject toy = Instantiate(objectToSpawn, new Vector3(0, 0, 0), Quaternion.identity);
            BoxCollider toyCollider = toy.GetComponent<BoxCollider>();
            if(toyCollider != null)
            {
                toy.transform.parent = transform;
                toy.transform.position = transform.position + new Vector3(0, 0.4f, 0);
            }
            else
            {
                toy.transform.parent = transform;
                toy.transform.position = transform.position + new Vector3(0, 0.35f, 0);
            }

            // Play spawn sound
            if (audioSource != null && spawnSound != null)
            {
                audioSource.PlayOneShot(spawnSound);  // Play the sound effect
            }

            currentSpawnTime = spawnTime;
        }
    }
}

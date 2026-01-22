using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubmittingTable : MonoBehaviour
{
     public GameObject smokeEffect;
    public GameObject gameManager;
    [Header("Audio")]
    public AudioClip correctSubmitSound;  // Sound for correct order submission
    public AudioClip wrongSubmitSound;    // Sound for wrong order submission
    private AudioSource submitAudioSource;
    float submitTime = 0.25f;
    void Start()
    {
        // Set up the submit sound audio source
        submitAudioSource = gameObject.AddComponent<AudioSource>();
        submitAudioSource.playOnAwake = false;
        submitAudioSource.loop = false;
    }
    
    public void SubmitToy()
    {
        GameObject toy = transform.GetChild(1).gameObject;
        bool isCorrectOrder = gameManager.GetComponent<GameManager>().removeToyFromList(toy.GetComponent<Toy>().toyType);

        // Play appropriate sound based on submission result
        if (isCorrectOrder)
        {
            if (correctSubmitSound != null)
            {
                submitAudioSource.clip = correctSubmitSound;
                submitAudioSource.Play();
            }
            StartCoroutine(SuccessfulSubmit(toy));
        }
        else
        {
            if (wrongSubmitSound != null)
            {
                submitAudioSource.clip = wrongSubmitSound;
                submitAudioSource.Play();
            }
            // Optionally return toy to player or handle wrong submission
            Destroy(toy);
        }
    }

    IEnumerator SuccessfulSubmit(GameObject toy)
    {
        yield return new WaitForSeconds(submitTime);
        
        // Spawn Smoke
        GameObject smoke = Instantiate(smokeEffect, new Vector3(0, 0, 0), Quaternion.identity);
        smoke.transform.position = transform.position + new Vector3(0, 0.4f, 0);
        // Make the smoke face the camera
        smoke.transform.LookAt(Camera.main.transform);
        // Keep the smoke effect upright
        smoke.transform.rotation = Quaternion.Euler(0, smoke.transform.rotation.eulerAngles.y, 0);

        Destroy(toy);
    }
}

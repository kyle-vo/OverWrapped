using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorkingTableController : MonoBehaviour
{
    public GameObject carFinishedPrefab;
    public GameObject helicopterFinishedPrefab;
    public GameObject smokeEffectPrefab;
    public Canvas progressCanvas;
    private GameObject progressBar;
    private GameObject currentProgressBar;
    private Canvas currentProgressCanvas;
    private ProgressBar progressBarScript;
    
    public bool isWorking = false;
    private float defaultWorkTime = 2f;
    float workTime;
    public AudioClip finishWorkSound;
    public AudioClip workInProgressSound;
    private AudioSource workAudioSource;   // For work in progress sound
    private AudioSource finishAudioSource; // Separate source for finish sound

    void Start()
    {
        workTime = defaultWorkTime;
        
        // Setup work in progress audio source
        workAudioSource = gameObject.AddComponent<AudioSource>();
        workAudioSource.playOnAwake = false;
        workAudioSource.loop = true;
        
        // Setup finish sound audio source
        finishAudioSource = gameObject.AddComponent<AudioSource>();
        finishAudioSource.playOnAwake = false;
        finishAudioSource.loop = false;
    }

    void Update()
    {
        if(isWorking)
        {
            workTime -= Time.deltaTime;
            if(currentProgressCanvas == null)
            {
                CreateProgressBar();
            }
            float progress = Mathf.Round(((defaultWorkTime - workTime) / defaultWorkTime) * 100);
            progressBarScript.BarValue = (workTime > 0) ? progress : 100f;

            // Start playing the work-in-progress sound if it isn't playing already
            if (!workAudioSource.isPlaying && workInProgressSound != null)
            {
                workAudioSource.clip = workInProgressSound;
                workAudioSource.Play();
            }
        }
    }

    public void StopWork()
    {
        isWorking = false;
        workTime = defaultWorkTime;
        Invoke("RemoveProgressBar", .1f);

        // Stop only the work in progress sound
        if (workAudioSource.isPlaying)
        {
            workAudioSource.Stop();
        }
    }

    // Creates the progress bar above the working table
    public void CreateProgressBar()
    {
        Camera mainCamera = Camera.main;
        currentProgressCanvas = Instantiate(progressCanvas, transform);
        currentProgressCanvas.worldCamera = mainCamera; // Set the Event Camera

        currentProgressBar = currentProgressCanvas.transform.GetChild(0).gameObject;

        progressBarScript = currentProgressBar.GetComponent<ProgressBar>();
        progressBarScript.Title = "Progress";
        Vector3 offset = new Vector3(0, 1.5f, 0);
        currentProgressCanvas.transform.position = offset + transform.position;

        // Reset the Y rotation to zero to keep the progress bar level
        float cameraRotationX = mainCamera.transform.rotation.eulerAngles.x;
        Vector3 rotation = currentProgressCanvas.transform.eulerAngles;
        rotation.x = -cameraRotationX;
        rotation.y = 0;
        Debug.Log("________" + cameraRotationX);
        currentProgressCanvas.transform.eulerAngles = rotation;
        float distance = Vector3.Distance(currentProgressCanvas.transform.position, mainCamera.transform.position);
        float scale = Mathf.Clamp(1f * (2f - (15f / distance)), 0.5f, 1.5f);
        currentProgressCanvas.GetComponent<RectTransform>().localScale = new Vector3(scale, scale, scale);
    }

    public void RemoveProgressBar()
    {
        if (currentProgressBar == null) return;
        Destroy(currentProgressCanvas.gameObject);
        currentProgressCanvas = null;
        currentProgressBar = null;
        progressBarScript = null;
    }
    
    // Returns a boolean signifying whether the toy is finished
    public bool WorkOnToy(GameObject toyOnThisTable)
    {
        Toy toy = toyOnThisTable.GetComponent<Toy>();
        if (toy == null) return false;

        if (isWorking && workTime <= 0.0f)
        {
            Vector3 position = toyOnThisTable.transform.position;
            Destroy(toyOnThisTable);

            GameObject finishedToy = null;

            switch (toy.toyType)
            {
                case Toy.ToyType.Car:
                    finishedToy = Instantiate(carFinishedPrefab, position, Quaternion.identity);
                    break;
                case Toy.ToyType.Helicopter:
                    finishedToy = Instantiate(helicopterFinishedPrefab, position, Quaternion.identity);
                    break;
                default:
                    Debug.LogWarning("Toy type not recognized.");
                    break;
            }

            if (finishedToy != null)
            {
                finishedToy.transform.SetParent(transform);
                progressBarScript.Title = "Done";

                GameObject smoke = Instantiate(smokeEffectPrefab, transform.position + Vector3.up, Quaternion.identity);
                smoke.transform.LookAt(Camera.main.transform);
                smoke.transform.rotation = Quaternion.Euler(0, smoke.transform.rotation.eulerAngles.y, 0);

                // Stop the work in progress sound
                if (workAudioSource.isPlaying)
                {
                    workAudioSource.Stop();
                }

                // Play the finish sound on its separate audio source
                if (finishWorkSound != null)
                {
                    finishAudioSource.clip = finishWorkSound;
                    finishAudioSource.Play();
                    
                    // Wait for the finish sound to complete before stopping work
                    StartCoroutine(StopWorkAfterSound());
                }
                else
                {
                    StopWork();
                }

                return true;
            }
        }
        return false;
    }

    private IEnumerator StopWorkAfterSound()
    {
        // Wait for the finish sound to complete
        yield return new WaitForSeconds(finishWorkSound.length);
        StopWork();
    }
}

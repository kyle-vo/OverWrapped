using System.Collections;
using UnityEngine;
using Supercyan.FreeSample;

public class SnowTileBehavior : MonoBehaviour
{
    public float slowDuration = 3f;
    public float slowMultiplier = 0.5f;
    public ParticleSystem snowParticles;
    public AudioClip snowStepSound;
    public float volumeScale = 2f;  // Increased default volume

    private Vector3 startScale;
    private Vector3 targetScale;
    private ParticleSystem activeParticles;
    private Coroutine snowEffectCoroutine;
    private bool isEffectActive = false;
    private float animDuration = 0.25f;
    private float timer;
    private AudioSource audioSource;
    private bool isGrowing;
    private bool isShrinking;
    private float lifetime = 10f;
    private void Start()
    {
        StartCoroutine(StartLifetime());
        isGrowing = true;
        var indicator = gameObject.AddComponent<TileIndicator>();
        indicator.tileType = TileIndicator.TileType.Snow;

        startScale = new Vector3(0.001f, transform.localScale.y, 0.001f);
        targetScale = new Vector3(0.1f, transform.localScale.y, 0.1f);
        transform.localScale = startScale;

        // Setup audio source with louder settings
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.7f;    // Reduced spatial blend for louder overall sound (0 = 2D, 1 = fully 3D)
        audioSource.minDistance = 2f;        // Increased minimum distance
        audioSource.maxDistance = 20f;       // Increased maximum distance
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.priority = 20;          // Default priority (0 = most important, 256 = least important)
        audioSource.volume = volumeScale;    // Set initial volume
        audioSource.dopplerLevel = 0f;       // Disable doppler effect
    }

    public void Update()
    {
        // Update the timer
        timer += Time.deltaTime / animDuration;
        if (isGrowing)
        {
            // Ease Out: Start fast, then slow
            transform.localScale = Vector3.Lerp(startScale, targetScale, EaseOut(timer));
        }
        else if (isShrinking)
        {
            transform.localScale = Vector3.Lerp(targetScale, startScale, EaseIn(timer));
        }

        if (isGrowing && timer >= 1f)
        {
            isGrowing = !isGrowing;
        }
        else if (isShrinking && timer >= 1f)
        {
            isShrinking = !isShrinking;
            Destroy(gameObject);
        }

    }

    private float EaseOut(float t)
    {
        return 1 - Mathf.Pow(1 - t, 2);
    }

    private float EaseIn(float t)
    {
        return Mathf.Pow(t, 2);
    }

    private void OnDestroy()
    {
        CleanupParticles();
    }
    

    private void CleanupParticles()
    {
        if (activeParticles != null)
        {
            activeParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Destroy(activeParticles.gameObject);
            activeParticles = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isEffectActive)
        {
            SimpleSampleCharacterControl controller = other.GetComponent<SimpleSampleCharacterControl>();
            if (controller != null && snowParticles != null)
            {
                // Play snow step sound with enhanced volume
                if (snowStepSound != null && audioSource != null)
                {
                    audioSource.clip = snowStepSound;
                    audioSource.volume = volumeScale;
                    audioSource.pitch = Random.Range(0.95f, 1.05f);  // Slight pitch variation
                    audioSource.Play();
                }

                if (snowEffectCoroutine != null)
                {
                    StopCoroutine(snowEffectCoroutine);
                }
                snowEffectCoroutine = StartCoroutine(ApplySnowEffect(controller, other.transform));
            }
        }
    }

    private IEnumerator StartLifetime()
    {
        yield return new WaitForSeconds(lifetime);
        isShrinking = true;
        timer = 0;
    }


    private IEnumerator ApplySnowEffect(SimpleSampleCharacterControl controller, Transform player)
    {
        if (isEffectActive) yield break;

        isEffectActive = true;
        Debug.Log("Snow effect applied.");
        
        float originalSpeed = controller.m_moveSpeed;
        if (originalSpeed <= 0) originalSpeed = 5f;
        
        float newSpeed = originalSpeed * slowMultiplier;
        if (newSpeed > 0)
        {
            controller.m_moveSpeed = newSpeed;
        }
        else
        {
            controller.m_moveSpeed = 0.1f;
        }

        CleanupParticles();

        if (snowParticles != null)
        {
            activeParticles = Instantiate(snowParticles, player.position + Vector3.up, Quaternion.identity);
            activeParticles.Play();
        }

        float elapsedTime = 0f;
        while (elapsedTime < slowDuration)
        {
            if (activeParticles != null)
            {
                activeParticles.transform.position = player.position + Vector3.up;
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (originalSpeed > 0)
        {
            controller.m_moveSpeed = originalSpeed;
        }
        else
        {
            controller.m_moveSpeed = 5f;
        }

        CleanupParticles();
        isEffectActive = false;

        Debug.Log("Snow effect ended. Speed restored to: " + controller.m_moveSpeed);
        Destroy(gameObject);
    }
}
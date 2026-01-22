using UnityEngine;
using System.Collections;
using Supercyan.FreeSample;
using System.Collections.Generic;
using System;

public class FreezeTileBehavior : MonoBehaviour
{
    public float freezeDuration = 3f;
    public Material frostOverlayMaterial;
    public AudioClip freezeSound;
    public float volumeScale = 2f;

    private Vector3 startScale;
    private Vector3 targetScale;
    private float animDuration = 0.25f;
    private float timer;
    private bool isFrozen = false;
    private AudioSource audioSource;
    private bool isGrowing;
    private bool isShrinking;
    private float lifetime = 3f;
    private bool isDestroying = false;

    private void Start()
    {
        StartCoroutine(StartLifetime());
        isGrowing = true;
        
        var indicator = gameObject.AddComponent<TileIndicator>();
        indicator.tileType = TileIndicator.TileType.Freeze;

        startScale = new Vector3(0.001f, transform.localScale.y, 0.001f);
        targetScale = new Vector3(0.1f, transform.localScale.y, 0.1f);
        transform.localScale = startScale;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.7f;
        audioSource.minDistance = 2f;
        audioSource.maxDistance = 20f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.priority = 20;
        audioSource.volume = volumeScale;
        audioSource.dopplerLevel = 0f;
    }

    public void Update()
    {
        timer += Time.deltaTime / animDuration;
        if (isGrowing)
        {
            transform.localScale = Vector3.Lerp(startScale, targetScale, EaseOut(timer));
        }
        else if(isShrinking && !isFrozen) // Only shrink if not currently freezing a player
        {
            transform.localScale = Vector3.Lerp(targetScale, startScale, EaseIn(timer));
        }

        if (isGrowing && timer >= 1f)
        {
            isGrowing = false;
        }
        else if (isShrinking && timer >= 1f && !isFrozen)
        {
            isShrinking = false;
            DestroyTile();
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDestroying)
        {
            SimpleSampleCharacterControl controller = other.GetComponent<SimpleSampleCharacterControl>();
            if (controller != null && controller.player != null && !controller.player.IsFrozen)
            {
                if (freezeSound != null && audioSource != null)
                {
                    audioSource.clip = freezeSound;
                    audioSource.volume = volumeScale;
                    audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                    audioSource.Play();
                }

                isFrozen = true;
                StartCoroutine(ApplyFrostEffect(other.gameObject));
                StartCoroutine(controller.player.Freeze(freezeDuration));
            }
        }
    }

    private IEnumerator StartLifetime()
    {
        yield return new WaitForSeconds(lifetime);
        if (!isFrozen) // Only start shrinking if not currently freezing a player
        {
            isShrinking = true;
            timer = 0;
        }
    }

    private IEnumerator ApplyFrostEffect(GameObject player)
    {
        SkinnedMeshRenderer[] skinnedRenderers = player.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        MeshRenderer[] meshRenderers = player.GetComponentsInChildren<MeshRenderer>(true);
        
        List<Renderer> allRenderers = new List<Renderer>();
        allRenderers.AddRange(skinnedRenderers);
        allRenderers.AddRange(meshRenderers);

        Dictionary<Renderer, Material[]> originalMaterials = new Dictionary<Renderer, Material[]>();

        foreach (Renderer renderer in allRenderers)
        {
            originalMaterials[renderer] = new Material[renderer.materials.Length];
            renderer.materials.CopyTo(originalMaterials[renderer], 0);
            
            Material[] newMaterials = new Material[renderer.materials.Length + 1];
            
            for (int i = 0; i < renderer.materials.Length; i++)
            {
                newMaterials[i] = new Material(renderer.materials[i]);
            }
            
            newMaterials[renderer.materials.Length] = new Material(frostOverlayMaterial);
            
            try
            {
                renderer.materials = newMaterials;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to apply materials to {renderer.gameObject.name}: {e.Message}");
            }
        }

        yield return new WaitForSeconds(freezeDuration);

        if (freezeSound != null && audioSource != null)
        {
            audioSource.pitch = UnityEngine.Random.Range(1.1f, 1.2f);
            audioSource.Play();
        }

        foreach (Renderer renderer in allRenderers)
        {
            if (originalMaterials.ContainsKey(renderer))
            {
                try
                {
                    renderer.materials = originalMaterials[renderer];
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to restore materials for {renderer.gameObject.name}: {e.Message}");
                }
            }
        }

        // Start the destruction sequence after the freeze effect is complete
        StartCoroutine(DestroyAfterFreeze());
    }

    private IEnumerator DestroyAfterFreeze()
    {
        isFrozen = false;
        isShrinking = true;
        timer = 0;
        yield return new WaitForSeconds(animDuration);
        DestroyTile();
    }

    private void DestroyTile()
    {
        if (!isDestroying)
        {
            isDestroying = true;
            Destroy(gameObject);
        }
    }
}
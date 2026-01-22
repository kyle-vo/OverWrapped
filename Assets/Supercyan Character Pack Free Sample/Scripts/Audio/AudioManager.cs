using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [System.Serializable]
    public class SoundEffect
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume = 1f;
        [Range(0.5f, 1.5f)]
        public float pitch = 1f;
    }

    [Header("Player Movement Sounds")]
    public SoundEffect jumpSound;
    public SoundEffect dashSound;
    
    [Header("Object Interaction Sounds")]
    public SoundEffect pickupSound;
    public SoundEffect dropSound;
    public SoundEffect throwSound;
    public SoundEffect placeOnTableSound;
    
    private AudioSource audioSource;
    public float soundEffectVolume = 0f;

    private void Awake()
    {
        soundEffectVolume = PlayerPrefs.GetFloat("SoundEffectVolume", 0.1f);
    }

    public void PlaySound(SoundEffect sound, Vector3 position = default)
    {
        if (sound != null && sound.clip != null)
        {
            // Use AudioSource.PlayClipAtPoint for 3D spatial sound
            if (position == default)
            {
                position = Camera.main.transform.position;
            }
            float finalVolume = soundEffectVolume;
            Debug.Log("Set Sound Effect Volume to: " + soundEffectVolume);
            AudioSource.PlayClipAtPoint(sound.clip, position, finalVolume);
        }
    }

    // Convenience methods for playing specific sounds
    public void PlayJumpSound() => PlaySound(jumpSound);
    public void PlayDashSound() => PlaySound(dashSound);
    public void PlayPickupSound() => PlaySound(pickupSound);
    public void PlayDropSound() => PlaySound(dropSound);
    public void PlayThrowSound() => PlaySound(throwSound);
    public void PlayPlaceOnTableSound() => PlaySound(placeOnTableSound);
}
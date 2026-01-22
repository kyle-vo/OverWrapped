using UnityEngine;
using UnityEngine.UI;

public class SFXVolumeControl : MonoBehaviour
{
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("SoundEffectVolume", 0.1f);
        sfxSlider.value = savedVolume;

        sfxSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private void OnVolumeChanged(float volume)
    {
        PlayerPrefs.SetFloat("SoundEffectVolume", volume);
        PlayerPrefs.Save();
    }
}

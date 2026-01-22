using UnityEngine;
using UnityEngine.UI;

public class HeartDisplay : MonoBehaviour
{
    public Sprite activeHeart;    // Assign the red heart sprite
    public Sprite inactiveHeart;  // Assign the grey heart sprite
    private Image heartImage;

    void Awake()
    {
        heartImage = GetComponent<Image>();
    }

    public void SetActive(bool active)
    {
        heartImage.sprite = active ? activeHeart : inactiveHeart;
    }
}
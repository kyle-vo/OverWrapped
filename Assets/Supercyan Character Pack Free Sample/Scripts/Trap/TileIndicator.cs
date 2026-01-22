using System.Collections;
using UnityEngine;

public class TileIndicator : MonoBehaviour
{
    public enum TileType
    {
        Freeze,
        Snow
    }

    [Header("Settings")]
    public TileType tileType;
    public float floatHeight = 1.0f;
    public float bobSpeed = 1f;
    public float bobAmount = 0.1f;
    
    [Header("Visual Elements")]
    public Sprite iconSprite;
    
    private GameObject indicator;
    private GameObject iconInstance;
    private Vector3 startPosition;
    private float timeOffset;
    private float waitTime = 0.3f;
    private bool isWaiting = true;

    void Start()
    {
        StartCoroutine(Initialize());
    }

    IEnumerator Initialize()
    {
        yield return new WaitForSeconds(waitTime);
        isWaiting = false;
        CreateIndicator();
        timeOffset = Random.Range(0f, 2f * Mathf.PI);
        startPosition = indicator.transform.position;
    }

    void CreateIndicator()
    {
        indicator = new GameObject($"{tileType}Indicator");
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.up * floatHeight;

        if (iconSprite != null)
        {
            iconInstance = new GameObject("TileIcon");
            iconInstance.transform.SetParent(indicator.transform);
            
            SpriteRenderer spriteRenderer = iconInstance.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = iconSprite;
            spriteRenderer.sortingOrder = 1;
            
        iconInstance.transform.localPosition = new Vector3(0, 0.3f, 0); // Increased Y from 0 to 1.5
            iconInstance.transform.localScale = Vector3.one * 0.5f; // Made slightly larger since it's the only element
            iconInstance.AddComponent<Billboard>();
        }
    }

    void Update()
    {
        if (isWaiting) return;
        float newY = startPosition.y + Mathf.Sin((Time.time + timeOffset) * bobSpeed) * bobAmount;
        indicator.transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }

    void OnDestroy()
    {
        if (indicator != null) Destroy(indicator);
    }
}
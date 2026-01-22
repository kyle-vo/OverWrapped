using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StationIndicator : MonoBehaviour
{
    public enum StationType
    {
        SpawnCar,
        SpawnHelicopter,
        Working,
        Painting,
        Wrapping,
        Submitting
    }

    [Header("Settings")]
    public StationType stationType;
    public float floatHeight = 1.5f;
    public float bobSpeed = 1f;
    public float bobAmount = 0.1f;
    
    [Header("Visual Elements")]
    public Sprite iconSprite;  // Assign the sprite directly instead of a prefab
    public Color stationColor = Color.white;
    public string customText;
    
    private GameObject indicator;
    private GameObject iconInstance;
    private TextMeshPro stationText;
    private Vector3 startPosition;
    private float timeOffset;

    void Start()
    {
        CreateIndicator();
        timeOffset = Random.Range(0f, 2f * Mathf.PI);
        startPosition = indicator.transform.position;
    }

    void CreateIndicator()
    {
        indicator = new GameObject($"{stationType}Indicator");
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.up * floatHeight;

        if (iconSprite != null)
        {
            iconInstance = new GameObject("StationIcon");
            iconInstance.transform.SetParent(indicator.transform);
            
            SpriteRenderer spriteRenderer = iconInstance.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = iconSprite;
            spriteRenderer.sortingOrder = 1;
            
            //Change icon position up or down
            iconInstance.transform.localPosition = new Vector3(0, -1.0f, 0);
            iconInstance.transform.localScale = Vector3.one * 0.5f;
            iconInstance.AddComponent<Billboard>();
        }

        GameObject textObj = new GameObject("StationText");
        textObj.transform.SetParent(indicator.transform);
        //Change text position up or down
        textObj.transform.localPosition = iconInstance != null ? new Vector3(0, -1.5f, 0) : Vector3.zero;
        
        stationText = textObj.AddComponent<TextMeshPro>();
        stationText.alignment = TextAlignmentOptions.Center;
        stationText.fontSize = 2;
        stationText.material = new Material(Shader.Find("TextMeshPro/Distance Field"));
        
        textObj.AddComponent<Billboard>();
        SetStationAppearance();
    }

    void SetStationAppearance()
    {
        switch (stationType)
        {
            case StationType.SpawnCar:
                stationText.text = "Spawn Car";
                stationText.color = new Color(0.2f, 0.8f, 0.2f);
                break;
            case StationType.SpawnHelicopter:
                stationText.text = "Spawn Helicopter";
                stationText.color = new Color(0.2f, 0.8f, 0.2f);
                break;
            case StationType.Working:
                stationText.text = "Assemble";
                stationText.color = new Color(0.8f, 0.6f, 0.2f);
                break;
            case StationType.Painting:
                stationText.text = "Paint";
                stationText.color = new Color(0.2f, 0.6f, 0.8f);
                break;
            case StationType.Wrapping:
                stationText.text = "Wrap Gifts";
                stationText.color = new Color(0.8f, 0.2f, 0.8f);
                break;
            case StationType.Submitting:
                stationText.text = "Submit";
                stationText.color = new Color(0.8f, 0.2f, 0.2f);
                break;
        }

        if (stationColor != Color.white)
        {
            stationText.color = stationColor;
        }
    }

    void Update()
    {
        float newY = startPosition.y + Mathf.Sin((Time.time + timeOffset) * bobSpeed) * bobAmount;
        indicator.transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }

    void OnDestroy()
    {
        if (indicator != null) Destroy(indicator);
    }
}

public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        transform.LookAt(Camera.main.transform);
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y + 180, 0);
    }
}
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class AnimatedMainMenu : MonoBehaviour
{
    [Header("Menu References")]
    public GameObject mainMenuCanvas;
    public Image titleImage;
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Snow Effect Settings")]
    [SerializeField] private GameObject snowflakePrefab;
    [SerializeField] private int maxSnowflakes = 100;
    [SerializeField] private Vector2 snowSpeedRange = new Vector2(50f, 150f);
    [SerializeField] private Vector2 snowScaleRange = new Vector2(0.5f, 1.5f);

    private List<GameObject> snowflakes = new List<GameObject>();
    private Camera mainCamera;
    private Canvas snowCanvas; // Separate canvas for snowflakes

    private void Start()
    {
        mainCamera = Camera.main;
        SetupSnowCanvas();
        InitializeSnowSystem();
        AnimateMenuElements();
    }

    private void SetupSnowCanvas()
    {
        // Create a separate canvas for snowflakes that sits behind the main menu
        GameObject snowCanvasObj = new GameObject("SnowCanvas");
        snowCanvasObj.transform.SetParent(transform);
        snowCanvas = snowCanvasObj.AddComponent<Canvas>();
        snowCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        snowCanvas.sortingOrder = -1; // Place behind main menu canvas
        
        // Add a canvas scaler to handle different screen sizes
        CanvasScaler scaler = snowCanvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1;
    }

    private void InitializeSnowSystem()
    {
        for (int i = 0; i < maxSnowflakes; i++)
        {
            CreateSnowflake();
        }
    }

    private void CreateSnowflake()
    {
        GameObject snowflake = Instantiate(snowflakePrefab, snowCanvas.transform);
        RectTransform rectTransform = snowflake.GetComponent<RectTransform>();
        
        // Set random position across the entire screen
        float randomX = Random.Range(0, Screen.width);
        float randomY = Random.Range(0, Screen.height);
        
        // Convert screen position to canvas position
        Vector2 screenPoint = new Vector2(randomX, randomY);
        Vector2 canvasPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)snowCanvas.transform,
            screenPoint,
            null,
            out canvasPosition
        );
        
        rectTransform.anchoredPosition = canvasPosition;

        // Disable raycast target on the snowflake image
        Image snowflakeImage = snowflake.GetComponent<Image>();
        if (snowflakeImage != null)
        {
            snowflakeImage.raycastTarget = false;
        }

        float scale = Random.Range(snowScaleRange.x, snowScaleRange.y);
        rectTransform.localScale = new Vector3(scale, scale, 1f);

        snowflakes.Add(snowflake);
    }

    private void Update()
    {
        UpdateSnowflakes();
    }

    private void UpdateSnowflakes()
    {
        foreach (GameObject snowflake in snowflakes.ToArray())
        {
            if (snowflake == null) continue;

            RectTransform rectTransform = snowflake.GetComponent<RectTransform>();
            
            float speed = Random.Range(snowSpeedRange.x, snowSpeedRange.y);
            Vector3 movement = new Vector3(
                Mathf.Sin(Time.time + rectTransform.position.x) * 0.5f, 
                -1f, 
                0f
            ) * speed * Time.deltaTime;
            
            rectTransform.Translate(movement);

            // Reset position when snowflake goes off screen
            if (!IsSnowflakeVisible(rectTransform))
            {
                // Reset to top of screen at random X position
                float randomX = Random.Range(0, Screen.width);
                Vector2 screenPoint = new Vector2(randomX, Screen.height + 50);
                Vector2 canvasPosition;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)snowCanvas.transform,
                    screenPoint,
                    null,
                    out canvasPosition
                );
                rectTransform.anchoredPosition = canvasPosition;
            }
        }
    }

    private bool IsSnowflakeVisible(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        Rect screenRect = new Rect(0, 0, Screen.width, Screen.height);
        
        foreach (Vector3 corner in corners)
        {
            if (screenRect.Contains(corner))
                return true;
        }
        return false;
    }

    // Rest of the code remains the same...
    private void AnimateMenuElements()
    {
        titleImage.transform.localScale = Vector3.zero;
        titleImage.transform.DOScale(1f, 1f)
            .SetEase(Ease.OutBounce)
            .OnComplete(() => {
                titleImage.transform
                    .DOLocalMoveY(titleImage.transform.localPosition.y + 10f, 1.5f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo);
            });

        titleImage.color = new Color(1f, 1f, 1f, 0f);
        titleImage.DOFade(1f, 0.5f);

        float buttonDelay = 0.2f;
        AnimateButton(playButton, buttonDelay);
        AnimateButton(settingsButton, buttonDelay * 2);
        AnimateButton(quitButton, buttonDelay * 3);
    }

    private void AnimateButton(Button button, float delay)
    {
        button.transform.localScale = Vector3.zero;
        button.transform.DOScale(1f, 0.5f)
            .SetEase(Ease.OutBack)
            .SetDelay(delay);

        button.GetComponent<RectTransform>()
            .DOShakeScale(0.5f, 0.1f, 10, 90, true)
            .SetAutoKill(false)
            .Pause();

        button.onClick.AddListener(() => {
            button.transform.DOPunchScale(Vector3.one * 0.2f, 0.2f);
        });
    }

    private void OnDestroy()
    {
        DOTween.Kill(transform);
        foreach (GameObject snowflake in snowflakes)
        {
            if (snowflake != null)
                Destroy(snowflake);
        }
    }
}
using TMPro;
using UnityEngine;

public class AutoScrolling : MonoBehaviour
{
    public TextMeshProUGUI text;
    private RectTransform boxRect; // RectTransform of the container
    private RectTransform textRect; // RectTransform of the text
    private Vector2 startPosition; // Starting position of the text
    private float pauseTime = 2f; // Pause duration at the end
    private float endTime = 0f; // Timer for reset
    private float startTime = 0f; // Timer for reset
    private float currentMovement = 0f; // Tracks how much has been moved
    private float scrollSpeed = 50f; // Speed of scrolling

    void Start()
    {
        textRect = text.GetComponent<RectTransform>();
        boxRect = GetComponent<RectTransform>();
        startPosition = textRect.anchoredPosition;
    }

    void Update()
    {
        // Recalculate moveAmount dynamically
        float moveAmount = textRect.rect.width - boxRect.rect.width + 26;

        // Only scroll if the text is larger than the container
        startTime += Time.deltaTime;
        if (moveAmount > 0 && startTime > pauseTime)
        {
            if (currentMovement < moveAmount)
            {
                // Move the text to the left
                float deltaMovement = scrollSpeed * Time.deltaTime;
                currentMovement += deltaMovement;

                // Clamp to avoid overshooting
                currentMovement = Mathf.Min(currentMovement, moveAmount);

                Vector2 currentPosition = textRect.anchoredPosition;
                textRect.anchoredPosition = new Vector2(startPosition.x - currentMovement, currentPosition.y);
            }
            else
            {
                // Pause at the end before resetting
                endTime += Time.deltaTime;
                if (endTime > pauseTime)
                {
                    // Reset position
                    endTime = 0f;
                    startTime = 0f;
                    currentMovement = 0f;
                    textRect.anchoredPosition = startPosition;
                }
            }
        }
        else
        {
            // If the text fits in the box, reset to the starting position
            textRect.anchoredPosition = startPosition;
        }
    }
}

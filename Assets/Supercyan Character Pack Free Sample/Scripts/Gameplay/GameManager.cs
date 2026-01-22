using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public Canvas MenuCanvas;
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    
    [Header("Toy System")]
    public GameObject toyImagePrefab;
    public GameObject toyDisplayContainer;
    public Sprite[] toySprites;
    
    [Header("Game Settings")]
    public float displaySpriteDuation = 5f;
    public float gameDuration = 180f;
    public float toyExpirationTime = 60f; // Time before toy expires
    public int maxLives = 3; // Maximum missed toys allowed
    
    private List<ToyInfo> activeToys = new List<ToyInfo>();
    private int maxToys = 10;
    private float currentTime;
    private bool gameStarted = false;
    private int score = 0;
    private int currentLives;

    [Header("Feedback")]
    public int wrongSubmitPenalty = 10;
    public TextMeshProUGUI penaltyText;

    [Header("Lives Display")]
    public GameObject heartPrefab;  // Prefab of the heart image
    public Transform heartsContainer;  // Container to hold the hearts
    public float heartSpacing = 10f;  // Space between hearts
    private List<GameObject> heartObjects = new List<GameObject>();
    
    [Header("End Game Message Styling")]
    public Color successColor = new Color(0.4f, 1f, 0.4f); // Green for victory
    public Color failureColor = new Color(1f, 0.4f, 0.4f); // Red for game over
    public float glowIntensity = 0.5f;
    public float shadowOffset = 5f;
    [SerializeField] private TextMeshProUGUI messageShadow; // Shadow text component
    public TextMeshProUGUI endGameMessageText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip victorySound;
    public AudioClip gameOverSound;
    public float victoryVolume = 1f;
    public float gameOverVolume = 1f;
    private Dictionary<Toy.ToyType, int> toyPoints = new Dictionary<Toy.ToyType, int> {
        { Toy.ToyType.Airplane, 10},
        { Toy.ToyType.Car, 10},
        { Toy.ToyType.Helicopter, 15}
    };

    // Class to track toy information
    private class ToyInfo
    {
        public GameObject toyObject;
        public float expirationTimer;
        public Image progressBar; // Reference to toy's timer visual

        public ToyInfo(GameObject toy, float timer, Image progress)
        {
            toyObject = toy;
            expirationTimer = timer;
            progressBar = progress;
        }
    }

    void Start()
    {
        if (heartPrefab == null)
        {
            Debug.LogError("Heart Prefab is not assigned!");
            return;
        }
        if (heartsContainer == null)
        {
            Debug.LogError("Hearts Container is not assigned!");
            return;
        }

        // Ensure the container has a layout group
        if (heartsContainer.gameObject.GetComponent<HorizontalLayoutGroup>() == null)
        {
            HorizontalLayoutGroup layout = heartsContainer.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = heartSpacing;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
        }

        currentLives = maxLives;
        InitializeLives();
        timerText.text = "03:00";
        scoreText.text = "Score: 0";
        penaltyText.gameObject.SetActive(false);
        StartCoroutine(StartCountdown());
    }

    void InitializeLives()
    {
        // Clear any existing hearts
        foreach (GameObject heart in heartObjects)
        {
            Destroy(heart);
        }
        heartObjects.Clear();

        // Create hearts for each life
        for (int i = 0; i < maxLives; i++)
        {
            GameObject heart = Instantiate(heartPrefab, heartsContainer);
            RectTransform heartRect = heart.GetComponent<RectTransform>();
            
            // Position the heart if not using layout group
            float xPos = i * (heartRect.rect.width + heartSpacing);
            heartRect.anchoredPosition = new Vector2(xPos, 0);
            
            // Initialize the heart image
            Image heartImage = heart.GetComponent<Image>();
            heartImage.color = Color.white; // Start fully visible
            
            heartObjects.Add(heart);
        }
    }

    private IEnumerator AnimateHeartLoss(int heartIndex)
    {
         if (heartIndex >= 0 && heartIndex < heartObjects.Count)
        {
            GameObject heartObj = heartObjects[heartIndex];
            RectTransform heartRect = heartObj.GetComponent<RectTransform>();
            Image heartImage = heartObj.GetComponent<Image>();

            // Store original values
            Vector3 originalScale = heartRect.localScale;
            Color originalColor = heartImage.color;

            // Pulse and fade out
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / duration;

                // Scale up and fade out
                float scale = 1f + (0.5f * (1f - progress));
                heartRect.localScale = originalScale * scale;
                heartImage.color = Color.Lerp(originalColor, new Color(1, 1, 1, 0.2f), progress);

                yield return null;
            }

            // Reset scale, keep transparent
            heartRect.localScale = originalScale;
            heartImage.color = new Color(1, 1, 1, 0.2f);
        }
    }


    void UpdateLivesDisplay()
    {
         // Update each heart's visibility based on current lives
        for (int i = 0; i < heartObjects.Count; i++)
        {
            Image heartImage = heartObjects[i].GetComponent<Image>();
            if (i < currentLives)
            {
                // Show full heart
                heartImage.color = Color.white;
            }
            else
            {
                // If this heart was just lost, animate it
                if (i == currentLives)
                {
                    StartCoroutine(AnimateHeartLoss(i));
                }
                else
                {
                    // Heart was already lost, just show as inactive
                    heartImage.color = new Color(1, 1, 1, 0.2f);
                }
            }
        }
    }

    public class ProgressBar : MonoBehaviour
    {
        private Image fillImage;
        private RectTransform fillRect;

        public void Initialize(Image fill)
        {
            fillImage = fill;
            fillRect = fill.GetComponent<RectTransform>();
        }

        public void SetProgress(float progress)
        {
            if (fillRect != null)
            {
                // Update the width of the fill area
                fillRect.anchorMax = new Vector2(progress, 1);
                // Update the color
                fillImage.color = Color.Lerp(Color.red, Color.green, progress);
            }
        }
    }
    void AddNewToyToList()
    {
        if (toySprites.Length > 0 && activeToys.Count < maxToys)
        {
            int randomIndex = Random.Range(0, toySprites.Length);
            Sprite selectedToy = toySprites[randomIndex];

            // Create toy container
            GameObject toyContainer = new GameObject("ToyContainer");
            toyContainer.transform.SetParent(toyDisplayContainer.transform, false);
            RectTransform containerRect = toyContainer.AddComponent<RectTransform>();
            containerRect.sizeDelta = new Vector2(100, 100);

            // Create toy image
            GameObject newToyImage = Instantiate(toyImagePrefab, toyContainer.transform);
            RectTransform toyRect = newToyImage.GetComponent<RectTransform>();
            toyRect.anchorMin = new Vector2(0, 0);
            toyRect.anchorMax = new Vector2(1, 1);
            toyRect.offsetMin = new Vector2(0, 0);
            toyRect.offsetMax = new Vector2(0, 0);
            
            Image toyImage = newToyImage.GetComponent<Image>();
            toyImage.sprite = selectedToy;

            // Create progress bar background
            GameObject progressBarObj = new GameObject("ProgressBarBackground");
            progressBarObj.transform.SetParent(toyContainer.transform, false);
            
            Image progressBarBg = progressBarObj.AddComponent<Image>();
            progressBarBg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            
            RectTransform progressBgRect = progressBarObj.GetComponent<RectTransform>();
            progressBgRect.anchorMin = new Vector2(0, 0);
            progressBgRect.anchorMax = new Vector2(1, 0);
            progressBgRect.sizeDelta = new Vector2(0, 10);
            progressBgRect.anchoredPosition = new Vector2(0, 5);

            // Create progress bar fill as a separate object
            GameObject fillArea = new GameObject("ProgressBarFill");
            fillArea.transform.SetParent(progressBarObj.transform, false);
            
            Image fillImage = fillArea.AddComponent<Image>();
            fillImage.color = Color.green;
            
            RectTransform fillRect = fillArea.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.sizeDelta = Vector2.zero;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            // Add a layout element to maintain size
            HorizontalLayoutGroup layout = toyDisplayContainer.GetComponent<HorizontalLayoutGroup>();
            if (layout == null)
            {
                layout = toyDisplayContainer.AddComponent<HorizontalLayoutGroup>();
                layout.spacing = 10;
                layout.padding = new RectOffset(10, 10, 10, 10);
                layout.childAlignment = TextAnchor.MiddleCenter;
            }

            // Create a custom progress bar component
            ProgressBar progressBar = fillArea.AddComponent<ProgressBar>();
            progressBar.Initialize(fillImage);

            ToyInfo newToyInfo = new ToyInfo(toyContainer, toyExpirationTime, fillImage);
            activeToys.Add(newToyInfo);
        }
    }

    void Update()
    {
        if (gameStarted)
        {
            // Update game timer
            currentTime -= Time.deltaTime;
            if (currentTime <= 0)
            {
                EndGame();
                return;
            }
            timerText.text = FormatTime(currentTime);

            // Update toy timers
            for (int i = activeToys.Count - 1; i >= 0; i--)
            {
                ToyInfo toy = activeToys[i];
                toy.expirationTimer -= Time.deltaTime;
                
                float progress = toy.expirationTimer / toyExpirationTime;
                
                // Get the ProgressBar component and update it
                ProgressBar progressBar = toy.toyObject.GetComponentInChildren<ProgressBar>();
                if (progressBar != null)
                {
                    progressBar.SetProgress(progress);
                }

                if (toy.expirationTimer <= 0)
                {
                    currentLives--;
                    UpdateLivesDisplay();
                    Destroy(toy.toyObject);
                    activeToys.RemoveAt(i);

                    if (currentLives <= 0)
                    {
                        EndGame();
                        return;
                    }
                }
            }
        }
    }

    public bool removeToyFromList(Toy.ToyType type)
    {
        if (activeToys.Count == 0)
            return false;

        // Get the first (oldest) toy in the list
        ToyInfo firstToy = activeToys[0];
        string firstToySpriteName = firstToy.toyObject.GetComponentInChildren<Image>().sprite.name;
        
        // Check if the submitted toy matches the first displayed toy
        if (toySprites[(int)type].name == firstToySpriteName)
        {
            // Correct order - remove the toy and award points
            Destroy(firstToy.toyObject);
            activeToys.RemoveAt(0);

            if (toyPoints.TryGetValue(type, out int points))
            {
                score += points;
                scoreText.text = "Score: " + score;
            }

            return true;
        }
        else
        {
            // Wrong order - apply score penalty
            score = Mathf.Max(0, score - wrongSubmitPenalty);
            scoreText.text = "Score: " + score;

            // Show penalty feedback
            if (penaltyText != null)
            {
                StartCoroutine(ShowPenaltyText());
            }

            ShowWrongOrderFeedback();
            return false;
        }
    }

    IEnumerator StartCountdown()
    {
        countdownText.gameObject.SetActive(true);
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "GO!";
        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);

        StartGame();
    }

    IEnumerator ToySelectionRoutine()
    {
        while (gameStarted)
        {
            AddNewToyToList();
            yield return new WaitForSeconds(displaySpriteDuation);
        }
    }

    void StartGame()
    {
        gameStarted = true;
        currentTime = gameDuration;
        StartCoroutine(ToySelectionRoutine());
    }

    void EndGame()
    {
        gameStarted = false;
        bool levelCompleted = currentLives > 0;
        
        timerText.gameObject.SetActive(false);
        
        // Configure the message style based on game outcome
        ConfigureEndGameMessage(levelCompleted);

        // Play appropriate sound
        PlayEndGameSound(levelCompleted);
        
        // Show the message with effects
        StartCoroutine(AnimateEndGameMessage(levelCompleted));

        // Get the current level name
        string currentLevel = SceneManager.GetActiveScene().name;
        
        // Save both game results and level completion
        PlayerPrefsManager.SaveGameResults(score, levelCompleted);
        if (levelCompleted)
        {
            PlayerPrefsManager.SaveLevelComplete(currentLevel, true);
            Debug.Log($"Saved completion for level: {currentLevel}");
        }
        
        StartCoroutine(ReturnToMenu());
    }

    private void ConfigureEndGameMessage(bool victory)
    {
        string message = victory ? "Level Complete!" : "Game Over!";
        
        // Configure main text
        endGameMessageText.gameObject.SetActive(true);
        endGameMessageText.text = message;
        endGameMessageText.color = victory ? successColor : failureColor;
        
        // Configure shadow text if present
        if (messageShadow != null)
        {
            messageShadow.gameObject.SetActive(true);
            messageShadow.text = message;
            messageShadow.color = new Color(0, 0, 0, 0.5f);
            messageShadow.rectTransform.anchoredPosition = 
                endGameMessageText.rectTransform.anchoredPosition + new Vector2(shadowOffset, -shadowOffset);
        }
        
        // Add outline effect
        TMP_Text tmpText = endGameMessageText.GetComponent<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.outlineWidth = 0.2f;
            tmpText.outlineColor = Color.black;
        }
    }

    private void PlayEndGameSound(bool victory)
    {
        if (audioSource != null)
        {
            // Stop any currently playing sounds
            audioSource.Stop();
            
            // Set the appropriate clip and volume
            AudioClip clipToPlay = victory ? victorySound : gameOverSound;
            float volume = victory ? victoryVolume : gameOverVolume;
            
            if (clipToPlay != null)
            {
                audioSource.clip = clipToPlay;
                audioSource.volume = volume;
                audioSource.Play();
            }
            else
            {
                Debug.LogWarning($"Missing audio clip for {(victory ? "victory" : "game over")} sound!");
            }
        }
        else
        {
            Debug.LogWarning("AudioSource component is not assigned!");
        }
    }

    private IEnumerator AnimateEndGameMessage(bool victory)
    {
        // Initial setup
        endGameMessageText.transform.localScale = Vector3.zero;
        if (messageShadow != null) messageShadow.transform.localScale = Vector3.zero;
        
        // Pop in animation
        float duration = 0.5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            
            // Bounce effect
            float scale = Mathf.Sin(progress * Mathf.PI * 0.5f);
            Vector3 currentScale = Vector3.one * scale;
            
            endGameMessageText.transform.localScale = currentScale;
            if (messageShadow != null) messageShadow.transform.localScale = currentScale;
            
            yield return null;
        }
        
        // Reset scale
        endGameMessageText.transform.localScale = Vector3.one;
        if (messageShadow != null) messageShadow.transform.localScale = Vector3.one;
        
        // Start glow/pulse effect
        StartCoroutine(GlowEffect(victory));
    }

    private IEnumerator GlowEffect(bool victory)
    {
        Color baseColor = victory ? successColor : failureColor;
        Color glowColor = Color.white;
        
        while (true)
        {
            float elapsed = 0f;
            float glowDuration = 1f;
            
            while (elapsed < glowDuration)
            {
                elapsed += Time.deltaTime;
                float glowProgress = (Mathf.Sin(elapsed / glowDuration * Mathf.PI * 2f) + 1f) * 0.5f;
                
                // Interpolate between base color and glow color
                endGameMessageText.color = Color.Lerp(baseColor, glowColor, glowProgress * glowIntensity);
                
                // Subtle scale pulse
                float scale = 1f + Mathf.Sin(elapsed / glowDuration * Mathf.PI * 2f) * 0.05f;
                endGameMessageText.transform.localScale = Vector3.one * scale;
                if (messageShadow != null) 
                {
                    messageShadow.transform.localScale = Vector3.one * scale;
                }
                
                yield return null;
            }
        }
    }

    IEnumerator ReturnToMenu()
    {
        // Give players time to see the final message
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");
    }


    string FormatTime(float time) {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    private IEnumerator ShowPenaltyText()
    {
        // Show penalty text
        penaltyText.gameObject.SetActive(true);
        penaltyText.text = $"-{wrongSubmitPenalty}";
        penaltyText.color = Color.red;

        // Animate the penalty text
        float duration = 1.0f;
        float elapsed = 0f;
        Vector2 startPos = penaltyText.rectTransform.anchoredPosition;
        Vector2 endPos = startPos + new Vector2(0, 50); // Move up

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            // Move up and fade out
            penaltyText.rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, progress);
            penaltyText.color = new Color(1, 0, 0, 1 - progress);

            yield return null;
        }

        penaltyText.gameObject.SetActive(false);
        penaltyText.rectTransform.anchoredPosition = startPos;
    }

    private void ShowWrongOrderFeedback()
    {
        if (activeToys.Count > 0)
        {
            StartCoroutine(WrongOrderFeedbackRoutine());
        }
    }

    private IEnumerator WrongOrderFeedbackRoutine()
    {
        ToyInfo firstToy = activeToys[0];
        Vector3 originalPosition = firstToy.toyObject.transform.position;
        
        // Simple shake effect
        for (int i = 0; i < 5; i++)
        {
            firstToy.toyObject.transform.position = originalPosition + new Vector3(0.2f, 0, 0);
            yield return new WaitForSeconds(0.05f);
            firstToy.toyObject.transform.position = originalPosition - new Vector3(0.2f, 0, 0);
            yield return new WaitForSeconds(0.05f);
        }
        
        firstToy.toyObject.transform.position = originalPosition;
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using DG.Tweening;

public class PlayerInputSelection : MonoBehaviour
{
    [System.Serializable]
    public class PlayerSelectUI
    {
        public GameObject container;
        public TextMeshProUGUI playerLabel;
        public Image playerModel;
        public TMP_Dropdown inputDropdown;

        public bool IsValid()
        {
            bool isValid = container != null && playerLabel != null && playerModel != null && inputDropdown != null;
            if (!isValid)
            {
                Debug.LogWarning($"PlayerSelectUI validation failed: container={container != null}, " +
                    $"label={playerLabel != null}, model={playerModel != null}, dropdown={inputDropdown != null}");
            }
            return isValid;
        }
    }

    [Header("UI References")]
    public PlayerSelectUI[] playerSelections;
    public float spacing = 400f;
    public Button nextButton;
    public Button backButton;
    public MainMenu mainMenu;
    public GameObject playersContainer;

    private void Awake()
    {
        ValidateReferences();
        SetupButtonListeners();
    }

    private void ValidateReferences()
    {
        Debug.Log($"PlayerInputSelection - Validating references: nextButton={nextButton != null}, " +
            $"backButton={backButton != null}, mainMenu={mainMenu != null}, " +
            $"playerSelections.Length={playerSelections?.Length ?? 0}");

        if (playerSelections != null)
        {
            for (int i = 0; i < playerSelections.Length; i++)
            {
                if (playerSelections[i] == null)
                {
                    Debug.LogError($"PlayerSelection {i} is null!");
                    continue;
                }
                playerSelections[i].IsValid();
            }
        }
    }

    private void SetupButtonListeners()
    {
        if (nextButton) 
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(HandleNext);
        }
        if (backButton)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(HandleBack);
        }
    }

    public void SetupPlayerSelection(int playerCount)
    {
        Debug.Log($"Setting up player selection for {playerCount} players");
        
        if (playerSelections == null || playerSelections.Length == 0)
        {
            Debug.LogError("PlayerSelections array is null or empty!");
            return;
        }

        // Reset all containers first
        foreach (var selection in playerSelections)
        {
            if (selection?.container != null)
            {
                selection.container.SetActive(false);
            }
        }

        // Calculate total width needed
        float totalWidth = (playerCount - 1) * spacing;
        float startX = -totalWidth / 2;

        // Activate and position the needed player selections
        for (int i = 0; i < playerCount; i++)
        {
            if (i >= playerSelections.Length)
            {
                Debug.LogError($"Not enough player selections for player {i + 1}");
                continue;
            }

            PlayerSelectUI selection = playerSelections[i];
            if (!selection.IsValid())
            {
                Debug.LogError($"Invalid player selection UI for player {i + 1}");
                continue;
            }

            selection.container.SetActive(true);

            // Position the container
            RectTransform rect = selection.container.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(startX + (spacing * i), 0);

            // Setup labels and initial state
            selection.playerLabel.text = $"Player {i + 1}";
            selection.container.transform.localScale = Vector3.zero;

            // Animate the container
            selection.container.transform.DOScale(1f, 0.5f)
                .SetEase(Ease.OutBack)
                .SetDelay(i * 0.2f);

            Debug.Log($"Setup complete for player {i + 1}");
        }
    }

    private void HandleNext()
    {
        Debug.Log("Next button clicked");
        CollectInputSelections();
        if (mainMenu != null)
        {
            mainMenu.SelectInputMethods();
        }
        else
        {
            Debug.LogError("MainMenu reference is missing!");
        }
    }

    private void HandleBack()
    {
        Debug.Log("Back button clicked");
        if (mainMenu != null)
        {
            // First disable this canvas
            gameObject.SetActive(false);
            mainMenu.ShowPlayerSelectScreen();
        }
        else
        {
            Debug.LogError("MainMenu reference is missing!");
        }
    }

    public void CollectInputSelections()
    {
        string values = "";
        foreach (var selection in playerSelections)
        {
            if (selection?.container != null && selection.container.activeSelf)
            {
                values += selection.inputDropdown.value + " ";
            }
        }

        PlayerPrefs.SetString("PlayerInputs", values);
        Debug.Log($"Collected input selections: {values}");
    }

    private void OnDestroy()
    {
        if (gameObject != null)
        {
            DOTween.Kill(transform);
        }
    }
}
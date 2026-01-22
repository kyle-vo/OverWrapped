using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;

public class MainMenu : MonoBehaviour {
    public GameObject mainMenuCanvas;
    public GameObject settingsCanvas;
    public GameObject settingsVolume;
    public GameObject playerSelectCanvas;
    public GameObject levelSelectCanvas;
    public GameObject resultCanvas;
    public GameObject inputSelectCanvas;
    public TextMeshProUGUI scoreText;
    public PlayerInputSelection inputSelection;

    [System.Serializable]
    public class LevelButton
    {
        public Button button;
        public string sceneName;
        public GameObject lockIcon; // Optional lock icon to show when level is locked
    }
    [Header("Level Selection")]
    public LevelButton[] levelButtons;

    private void Start() {
        SetupLevelButtons();
        UpdateLevelSelectUI();
        
        if (PlayerPrefs.GetInt(PlayerPrefsManager.Keys.SHOW_RESULTS, 0) == 1) 
        {
            ShowResults();
            PlayerPrefs.SetInt(PlayerPrefsManager.Keys.SHOW_RESULTS, 0);
            PlayerPrefs.Save();
        }
        else 
        {
            ShowMainMenu();
        }
    }

    public void ShowMainMenu() {
        mainMenuCanvas.SetActive(true);
        settingsCanvas.SetActive(false);
        playerSelectCanvas.SetActive(false);
        levelSelectCanvas.SetActive(false);
        resultCanvas.SetActive(false);
        settingsVolume.SetActive(false);
        inputSelectCanvas.SetActive(false);
    }
    public void ShowPlayerSelectScreen()
    {
        mainMenuCanvas.SetActive(false);
        settingsCanvas.SetActive(false);
        playerSelectCanvas.SetActive(true);
        levelSelectCanvas.SetActive(false);
        resultCanvas.SetActive(false);
        settingsVolume.SetActive(false);
        inputSelectCanvas.SetActive(false);
    }
    public void ShowSettings() {
        mainMenuCanvas.SetActive(false);
        settingsCanvas.SetActive(true);
    }
    public void ShowVolumeSettings() {
        settingsCanvas.SetActive(false);
        settingsVolume.SetActive(true);
    }
    public void SelectPlayerCount(int playerCount) {
        PlayerPrefs.SetInt(PlayerPrefsManager.Keys.PLAYER_COUNT, playerCount);
        playerSelectCanvas.SetActive(false);
        SetupInputCanvas(playerCount);
    }

    public void SetupInputCanvas(int playerCount)
    {
        // Show the input selection canvas
        inputSelectCanvas.SetActive(true);
        
        // Setup the player selection UI
        inputSelection.SetupPlayerSelection(playerCount);
    }

    public void SelectInputMethods()
    {
        inputSelection.CollectInputSelections();
        inputSelectCanvas.SetActive(false);
        ShowLevelSelect();
    }


    public void SelectLevel(string levelName)
    {
        Debug.Log($"Loading level: {levelName}");
        PlayerPrefs.SetString(PlayerPrefsManager.Keys.SELECTED_LEVEL, levelName);
        SceneManager.LoadScene(levelName);
    }

    public void PlayGame() {
        mainMenuCanvas.SetActive(false);
        playerSelectCanvas.SetActive(true);
    }

    public void ShowResults()
    {
        int finalScore = PlayerPrefs.GetInt(PlayerPrefsManager.Keys.FINAL_SCORE, 0);
        bool levelComplete = PlayerPrefs.GetInt(PlayerPrefsManager.Keys.LEVEL_COMPLETE, 0) == 1;
        scoreText.text = levelComplete ? 
            $"Level Complete!\nScore: {finalScore}" : 
            $"Game Over!\nScore: {finalScore}";

        mainMenuCanvas.SetActive(false);
        settingsCanvas.SetActive(false);
        playerSelectCanvas.SetActive(false);
        levelSelectCanvas.SetActive(false);
        settingsVolume.SetActive(false);
        resultCanvas.SetActive(true);
    }

    private void UpdateLevelSelectUI()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i == 0) // Level 1 is always unlocked
            {
                EnableLevel(levelButtons[i], true);
                Debug.Log($"Level 1 is always unlocked");
                continue;
            }

            string previousLevel = levelButtons[i - 1].sceneName;
            bool isUnlocked = PlayerPrefsManager.IsLevelCompleted(previousLevel);
            Debug.Log($"Checking if {previousLevel} is completed: {isUnlocked}");
            EnableLevel(levelButtons[i], isUnlocked);
        }
    }

    private void EnableLevel(LevelButton levelBtn, bool enabled)
    {
        levelBtn.button.interactable = enabled;
        if (levelBtn.lockIcon != null)
        {
            levelBtn.lockIcon.SetActive(!enabled);
        }
    }

    public void ShowLevelSelect()
    {
        mainMenuCanvas.SetActive(false);
        levelSelectCanvas.SetActive(true);
        UpdateLevelSelectUI();
    }


    private void SetupLevelButtons()
    {
        if (levelButtons == null) return;
        
        for (int i = 0; i < levelButtons.Length; i++)
        {
            var levelBtn = levelButtons[i];
            if (levelBtn.button != null)
            {
                // Store the scene name in a local variable to avoid closure issues
                string sceneName = levelBtn.sceneName;
                levelBtn.button.onClick.AddListener(() => SelectLevel(sceneName));
            }
        }
    }

    public void QuitGame() {
        Application.Quit();
    }
}
using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR
[InitializeOnLoad]
public class PlayerPrefsResetter
{
    static PlayerPrefsResetter()
    {
        // Subscribe to Play mode state changed event
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            // Clear all PlayerPrefs when exiting Play mode
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("PlayerPrefs cleared after ending play mode");
        }
    }
}
#endif

public static class PlayerPrefsManager
{
    // Constants for PlayerPrefs keys
    public static class Keys
    {
        public const string SHOW_RESULTS = "ShowResults";
        public const string FINAL_SCORE = "FinalScore";
        public const string LEVEL_COMPLETE = "LevelComplete";
        public const string PLAYER_COUNT = "PlayerCount";
        public const string SELECTED_LEVEL = "SelectedLevel";
    }

    // Helper methods for saving game state
    public static void SaveLevelComplete(string levelName, bool completed)
    {
        PlayerPrefs.SetInt($"Level_{levelName}_Completed", completed ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool IsLevelCompleted(string levelName)
    {
        return PlayerPrefs.GetInt($"Level_{levelName}_Completed", 0) == 1;
    }

    public static void SaveGameResults(int score, bool levelComplete)
    {
        PlayerPrefs.SetInt(Keys.FINAL_SCORE, score);
        PlayerPrefs.SetInt(Keys.LEVEL_COMPLETE, levelComplete ? 1 : 0);
        PlayerPrefs.SetInt(Keys.SHOW_RESULTS, 1);
        PlayerPrefs.Save();
    }

    public static void ClearAllProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
using System;
using Supercyan.FreeSample;
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour {
    public GameObject[] playerPrefabs; // Array for different player prefabs
    public Transform[] spawnPoints; // Spawn points for players
    public Canvas playerBoxUIPrefab; // UI prefab for player box
    public Canvas playerBoxContainer; // Container for player boxes
    private RectTransform playerBoxContainerRect;
    private float playerBoxWidth;
    private float playerBoxPadding;
    private int[] dropdownValues;
    private string[] boxColors = { "#ff7f64", "#99ff7a", "#80c7ff", "#fd84f4" };
    private float[] boxOpacity = { .60f, .15f, .15f, .60f };
    private string[] barColors = { "#942b15", "#1d4b0f", "#183f5d", "#4d1349" };

    private float previousPlayerBoxX;

    private void Start() {
        int playerCount = PlayerPrefs.GetInt("PlayerCount", 1);
        InitializePlayerUI(playerCount);

        if (PlayerPrefs.HasKey("PlayerInputs")) {
            string values = PlayerPrefs.GetString("PlayerInputs");
            string[] stringValues = values.Trim().Split(' ');

            dropdownValues = Array.ConvertAll(stringValues, int.Parse);
        }

        SpawnPlayers(playerCount);
    }

    private void InitializePlayerUI(float playerCount) {
        if (playerBoxContainer == null) return;
        playerBoxContainerRect = playerBoxContainer.GetComponent<RectTransform>();
        float containerWidth = playerBoxContainerRect.sizeDelta.x;
        playerBoxPadding = (containerWidth * .15f) / (playerCount + 1);
        playerBoxWidth = (containerWidth - containerWidth * .15f) / playerCount;
        float playerBoxStartX = -(playerBoxContainerRect.sizeDelta.x / 2);
        previousPlayerBoxX = -containerWidth / 2 - playerBoxWidth;
    }

    private Canvas getNextPlayerBox() {
        Canvas playerBoxUI = Instantiate(playerBoxUIPrefab);
        playerBoxUI.transform.SetParent(playerBoxContainer.transform, false);
        RectTransform playerBoxRect = playerBoxUI.GetComponent<RectTransform>();
        playerBoxRect.sizeDelta = new Vector2(playerBoxWidth, 64.5f);

        foreach (Transform child in playerBoxUI.transform) {
            if (child != null) {
                RectTransform childRect = child.GetComponent<RectTransform>();
                childRect.sizeDelta = new Vector2(playerBoxWidth, childRect.sizeDelta.y);
            }
        }

        float currentPlayerBoxX = previousPlayerBoxX + playerBoxPadding + playerBoxWidth;
        playerBoxRect.pivot = Vector3.zero;
        playerBoxRect.localPosition = new Vector2(currentPlayerBoxX, -40f);
        previousPlayerBoxX = currentPlayerBoxX;

        return playerBoxUI;
    }

    private void SpawnPlayers(int playerCount) {
        int controllerCount = 0;
        for (int i = 0; i < playerCount; i++) {
            if (i < spawnPoints.Length && i < playerPrefabs.Length) {
                GameObject selectedPrefab = playerPrefabs[i]; // Choose the prefab for the current player
                if (selectedPrefab == null) {
                    Debug.LogError($"Prefab for player {i + 1} is not assigned.");
                    continue;
                }

                Canvas playerBoxUI = getNextPlayerBox();

                PlayerBoxUI uiScript = selectedPrefab.GetComponent<PlayerBoxUI>();
                if (uiScript != null) {
                    uiScript.playerBoxUI = playerBoxUI;
                    uiScript.setBoxColor(boxColors[i], barColors[i], boxOpacity[i]);
                }
                
                SimpleSampleCharacterControl script = selectedPrefab.GetComponent<SimpleSampleCharacterControl>();
                if (script != null) {
                    script.input = (InputController.input)dropdownValues[i];
                }

                if (dropdownValues[i] == 2) script.controllerId = controllerCount++;
                // Spawn the player prefab at the correct spawn point
                Instantiate(selectedPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
            } else {
                Debug.LogWarning("Not enough spawn points or prefabs for the selected number of players.");
            }
        }
    }
}

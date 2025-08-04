using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MainUIManager : MonoBehaviour
{
    //General
    [SerializeField] private RelayManager relayManager;
    [SerializeField] private TextMeshProUGUI statusText;

    // Choose create or join
    [SerializeField] private GameObject MainMenuUI;
    [SerializeField] private Button createGameButton;
    [SerializeField] private Button joinGameButton;

    //Join game
    [SerializeField] private GameObject joinGameUI;
    [SerializeField] private TMP_InputField joinCodeInputField;
    [SerializeField] private Button joinButton;

    private void OnEnable()
    {
        // Initialize UI
        MainMenuUI.SetActive(true);
        joinGameUI.SetActive(false);
        createGameButton.onClick.AddListener(OnCreateGameClicked);
        joinGameButton.onClick.AddListener(OnJoinGameClicked);
        joinButton.onClick.AddListener(() => relayManager.JoinGame(joinCodeInputField.text));

        // Subscribe to RelayManager events
        relayManager.OnStatusUpdated += UpdateStatusText;
        relayManager.OnGameCreated += HandleGameCreated;
        relayManager.OnGameJoined += HandleGameJoined;

        // Initial status
        UpdateStatusText("Ready. Create or join a game.");
    }

    private void OnDisable()
    {
        // Unsubscribe from events to prevent memory leaks
        relayManager.OnStatusUpdated -= UpdateStatusText;
        relayManager.OnGameCreated -= HandleGameCreated;
        relayManager.OnGameJoined -= HandleGameJoined;
    }

    private void OnCreateGameClicked()
    {
        relayManager.CreateGame();
    }

    private void OnJoinGameClicked()
    {
        MainMenuUI.SetActive(false);
        joinGameUI.SetActive(true);
    }

    private void HandleGameCreated(string joinCode)
    {
        MainMenuUI.SetActive(false);
    }

    private void HandleGameJoined()
    {
        joinGameUI.SetActive(false);
    }

    private void UpdateStatusText(string message)
    {
        statusText.text = message;
    }
}
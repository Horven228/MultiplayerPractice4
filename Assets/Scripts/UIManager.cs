using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Lobby Panel")]
    [SerializeField] private GameObject lobbyPanel;
    [SerializeField] private TMP_Text lobbyStatusText;

    [Header("Game HUD")]
    [SerializeField] private GameObject gameHUDPanel;
    [SerializeField] private TMP_Text matchTimerText;
    [SerializeField] private TMP_Text playerScoreText;

    [Header("Results Panel")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text resultsText;

    private PlayerNetwork _localPlayer;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // ShowLobbyScreen(0, 2); 

        // Вместо этого просто спрячь всё, кроме ConnectionPanel (которая включена вручную)
        lobbyPanel.SetActive(false);
        gameHUDPanel.SetActive(false);
        resultsPanel.SetActive(false);
    }

    public void ShowLobbyScreen(int currentPlayers, int requiredPlayers)
    {
        lobbyPanel.SetActive(true);
        gameHUDPanel.SetActive(false);
        resultsPanel.SetActive(false);
        lobbyStatusText.text = $"Waiting for players: {currentPlayers}/{requiredPlayers}";
    }

    public void ShowGameHUD()
    {
        lobbyPanel.SetActive(false);
        gameHUDPanel.SetActive(true);
        resultsPanel.SetActive(false);
    }

    public void ShowResultsScreen(string results)
    {
        lobbyPanel.SetActive(false);
        gameHUDPanel.SetActive(false);
        resultsPanel.SetActive(true);
        resultsText.text = results;
    }

    public void UpdateLobbyCount(int current, int required)
    {
        if (lobbyPanel.activeSelf)
            lobbyStatusText.text = $"Waiting for players: {current}/{required}";
    }

    public void UpdateMatchTimer(float time)
    {
        if (gameHUDPanel.activeSelf)
            matchTimerText.text = $"Time: {Mathf.CeilToInt(time)}s";
    }

    public void UpdatePlayerScore(int score)
    {
        if (gameHUDPanel.activeSelf)
            playerScoreText.text = $"Score: {score}";
    }

    public void SetLocalPlayer(PlayerNetwork player)
    {
        _localPlayer = player;
        if (_localPlayer != null)
            UpdatePlayerScore(_localPlayer.Score.Value);
    }
}
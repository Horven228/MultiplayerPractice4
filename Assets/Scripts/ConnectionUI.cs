using TMPro;
using FishNet.Managing;
using FishNet;
using UnityEngine;

public class ConnectionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField _nicknameInput;
    [SerializeField] private TMP_InputField _ipInput;
    [SerializeField] private GameObject _connectionPanel;

    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private TMP_Text _lobbyStatusText;

    [SerializeField] private GameObject _resultsPanel;
    [SerializeField] private TMP_Text _resultsHeaderText;
    [SerializeField] private TMP_Text _resultsScoresText;
    [SerializeField] private TMP_Text _resultsTimerText;

    [SerializeField] private GameObject _gameInfoPanel;
    [SerializeField] private TMP_Text _matchTimerText;
    [SerializeField] private GameManager _gameManager;

    public static string PlayerNickname = "Player";
    public static string ServerIP = "127.0.0.1";

    private float _resultsCountdown = 5f;
    private bool _isCountingDown = false;

    public void StartAsHost()
    {
        SaveNickname();
        InstanceFinder.NetworkManager.TransportManager.Transport.SetClientAddress("127.0.0.1");
        InstanceFinder.ServerManager.StartConnection();
        InstanceFinder.ClientManager.StartConnection();
        _connectionPanel.SetActive(false);
    }

    public void StartAsClient()
    {
        SaveNickname();
        SaveServerIP();
        InstanceFinder.NetworkManager.TransportManager.Transport.SetClientAddress(ServerIP);
        InstanceFinder.ClientManager.StartConnection();
        _connectionPanel.SetActive(false);
    }

    private void SaveNickname()
    {
        string val = _nicknameInput.text;
        PlayerNickname = string.IsNullOrWhiteSpace(val) ? "Player_" + Random.Range(10, 99) : val.Trim();
    }

    private void SaveServerIP()
    {
        string val = _ipInput.text;
        ServerIP = string.IsNullOrWhiteSpace(val) ? "127.0.0.1" : val.Trim();
    }

    private void Update()
    {
        if (_isCountingDown && _resultsPanel.activeSelf)
        {
            _resultsCountdown -= Time.deltaTime;
            if (_resultsTimerText != null)
                _resultsTimerText.text = $"Возврат в лобби через {Mathf.CeilToInt(_resultsCountdown)}с...";
        }
    }

    public void UpdateMatchTimer(float time)
    {
        if (_matchTimerText) _matchTimerText.text = $"Time: {Mathf.CeilToInt(time)}";
    }

    public void OnConnectedPlayersChanged(int old, int next, bool asServ)
    {
        if (_lobbyStatusText && _gameManager)
            _lobbyStatusText.text = $"Ожидание игроков: {next}/{_gameManager.GetRequiredPlayers()}";
    }

    public void ShowLobbyPanel()
    {
        _lobbyPanel.SetActive(true); _gameInfoPanel.SetActive(false); _resultsPanel.SetActive(false);
        _isCountingDown = false;
    }

    public void ShowGamePanel()
    {
        _lobbyPanel.SetActive(false); _gameInfoPanel.SetActive(true); _resultsPanel.SetActive(false);
        _isCountingDown = false;
    }

    public void ShowResultsPanel(string txt)
    {
        _resultsPanel.SetActive(true);
        _gameInfoPanel.SetActive(false);
        _lobbyPanel.SetActive(false);

        if (_resultsHeaderText != null)
        {
            _resultsHeaderText.gameObject.SetActive(true);
            _resultsHeaderText.text = "Результаты боя";
        }

        if (_resultsScoresText != null) _resultsScoresText.text = txt;

        _resultsCountdown = 5f;
        _isCountingDown = true;
    }
}
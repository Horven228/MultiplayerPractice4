using FishNet.CodeGenerating;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    [SerializeField] private int _requiredPlayers = 2;
    [SerializeField] private ConnectionUI _connectionUI;
    [SerializeField] private float _matchDuration = 60f;

    [AllowMutableSyncType] public readonly SyncVar<GameState> CurrentState = new SyncVar<GameState>(GameState.WaitingForPlayers);
    [AllowMutableSyncType] public readonly SyncVar<int> ConnectedPlayers = new SyncVar<int>(0);
    [AllowMutableSyncType] public readonly SyncVar<float> MatchTimer = new SyncVar<float>(60f);

    public enum GameState { WaitingForPlayers, InProgress, ShowingResults }
    public int GetRequiredPlayers() => _requiredPlayers;

    private void Awake()
    {
        CurrentState.OnChange += OnGameStateChanged;
        MatchTimer.OnChange += (old, next, asServ) => _connectionUI.UpdateMatchTimer(next);
        ConnectedPlayers.OnChange += (old, next, asServ) => _connectionUI.OnConnectedPlayersChanged(old, next, asServ);
    }

    private void OnGameStateChanged(GameState oldValue, GameState newValue, bool asServer)
    {
        switch (newValue)
        {
            case GameState.WaitingForPlayers: _connectionUI.ShowLobbyPanel(); break;
            case GameState.InProgress: _connectionUI.ShowGamePanel(); break;
            case GameState.ShowingResults: _connectionUI.ShowResultsPanel(GetResultsText()); break;
        }
    }

    // --- НОВЫЙ МЕТОД НАЧИСЛЕНИЯ ОЧКОВ НА СЕРВЕРЕ ---
    [Server]
    public void ReportKill(NetworkConnection killer)
    {
        if (CurrentState.Value != GameState.InProgress) return;

        PlayerNetwork[] players = FindObjectsOfType<PlayerNetwork>();
        foreach (var p in players)
        {
            if (p.Owner == killer)
            {
                p.Score.Value++;
                Debug.Log($"[Server] {p.Nickname.Value} got a point! Score: {p.Score.Value}");
                break;
            }
        }
    }

    private string GetResultsText()
    {
        string results = "=== RESULTS ===\n";
        foreach (var p in FindObjectsOfType<PlayerNetwork>())
        {
            string name = string.IsNullOrEmpty(p.Nickname.Value) ? "Player " + p.OwnerId : p.Nickname.Value;
            results += $"{name}: {p.Score.Value} kills\n";
        }
        return results;
    }

    private void Update()
    {
        if (!base.IsServerInitialized) return;
        if (CurrentState.Value == GameState.InProgress)
        {
            MatchTimer.Value -= Time.deltaTime;
            if (MatchTimer.Value <= 0f) EndMatch();
        }
    }

    public override void OnStartServer()
    {
        CurrentState.Value = GameState.WaitingForPlayers;
        base.ServerManager.OnRemoteConnectionState += OnPlayerConnectionChanged;
        UpdateConnectedPlayers();
    }

    private void OnPlayerConnectionChanged(NetworkConnection conn, FishNet.Transporting.RemoteConnectionStateArgs args)
    {
        UpdateConnectedPlayers();
    }

    private void UpdateConnectedPlayers()
    {
        ConnectedPlayers.Value = base.ServerManager.Clients.Count;
        if (CurrentState.Value == GameState.WaitingForPlayers && ConnectedPlayers.Value >= _requiredPlayers)
            Invoke(nameof(StartMatch), 1f);
    }

    private void StartMatch()
    {
        CurrentState.Value = GameState.InProgress;
        MatchTimer.Value = _matchDuration;
    }

    private void EndMatch()
    {
        CurrentState.Value = GameState.ShowingResults;
        Invoke(nameof(ResetToLobby), 5f);
    }

    private void ResetToLobby()
    {
        foreach (PlayerNetwork p in FindObjectsOfType<PlayerNetwork>()) p.ResetPlayer();
        MatchTimer.Value = _matchDuration;
        CurrentState.Value = GameState.WaitingForPlayers;
        Invoke(nameof(CheckForRestart), 0.5f);
    }

    private void CheckForRestart()
    {
        if (ConnectedPlayers.Value >= _requiredPlayers) StartMatch();
    }
}
using UnityEngine;
using System.Collections;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Connection;

public class PlayerNetwork : NetworkBehaviour
{
    public readonly SyncVar<string> Nickname = new SyncVar<string>("Player");
    public readonly SyncVar<int> HP = new SyncVar<int>(100);
    public readonly SyncVar<bool> IsAlive = new SyncVar<bool>(true);
    public readonly SyncVar<int> Ammo = new SyncVar<int>(20);
    public readonly SyncVar<float> RespawnTime = new SyncVar<float>(0f);
    public readonly SyncVar<int> Score = new SyncVar<int>(0);

    private CharacterController _cc;
    private PlayerView _view;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _view = GetComponent<PlayerView>();
    }

    public override void OnStartNetwork()
    {
        Nickname.OnChange += (old, next, asServ) => _view?.UpdateNicknameUI(next);
        HP.OnChange += OnHpChanged;
        IsAlive.OnChange += OnIsAliveChanged;
        Ammo.OnChange += (old, next, asServ) => _view?.UpdateAmmoUI(next);
        Score.OnChange += (old, next, asServ) => _view?.UpdateScoreUI(next);
        RespawnTime.OnChange += (old, next, asServ) => _view?.UpdateRespawnTimer(next, IsAlive.Value);

        if (_view != null)
        {
            _view.UpdateNicknameUI(Nickname.Value);
            _view.UpdateHPUI(HP.Value);
            _view.UpdateAmmoUI(Ammo.Value);
            _view.UpdateScoreUI(Score.Value);
            _view.ToggleOverheadUI(IsAlive.Value);
        }

        if (base.Owner.IsLocalClient)
        {
            StartCoroutine(SendNicknameAfterSpawn());
        }
    }

    private IEnumerator SendNicknameAfterSpawn()
    {
        while (!base.IsClientInitialized) yield return null;
        yield return new WaitForSeconds(0.3f);
        SetNicknameServer(ConnectionUI.PlayerNickname);
    }

    private void OnHpChanged(int prev, int next, bool asServer)
    {
        _view?.UpdateHPUI(next);
        if (asServer && next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }

    // --- ИСПРАВЛЕННЫЙ МЕТОД УРОНА ---
    [Server]
    public void TakeDamage(int dmg, NetworkConnection attacker)
    {
        if (!IsAlive.Value) return;

        HP.Value -= dmg;

        if (HP.Value <= 0)
        {
            // Находим менеджер и вызываем ReportKill
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null) gm.ReportKill(attacker);
        }
    }

    [Server] public void Heal(int amt) => HP.Value = Mathf.Min(100, HP.Value + amt);
    [ServerRpc] public void ReloadServerRpc() => Ammo.Value = 20;

    private void OnIsAliveChanged(bool prev, bool next, bool asServer)
    {
        if (next == false) HidePlayer();
        else ShowPlayer();
    }

    private void HidePlayer()
    {
        Renderer[] rs = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in rs) r.enabled = false;
        if (TryGetComponent(out Collider col)) col.enabled = false;
        if (_cc != null) _cc.enabled = false;
        _view?.ToggleOverheadUI(false);
    }

    private void ShowPlayer()
    {
        Renderer[] rs = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in rs) r.enabled = true;
        if (TryGetComponent(out Collider col)) col.enabled = true;
        if (_cc != null) _cc.enabled = true;
        _view?.ToggleOverheadUI(true);
    }

    [Server]
    public void ResetPlayer()
    {
        HP.Value = 100;
        IsAlive.Value = true;
        Score.Value = 0;
        Ammo.Value = 20;
        Respawn();
    }

    private void Respawn()
    {
        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("Respawn");
        if (spawnPoints.Length > 0)
        {
            Vector3 newPos = spawnPoints[Random.Range(0, spawnPoints.Length)].transform.position;
            TeleportInternal(newPos);
            TeleportPlayerObservers(newPos);
        }
    }

    private IEnumerator RespawnRoutine()
    {
        float timer = 3f;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            RespawnTime.Value = timer;
            yield return null;
        }
        RespawnTime.Value = 0;
        HP.Value = 100;
        IsAlive.Value = true;
        Respawn();
    }

    private void TeleportInternal(Vector3 pos)
    {
        if (_cc != null) _cc.enabled = false;
        transform.position = pos;
        if (_cc != null) _cc.enabled = true;
    }

    [ObserversRpc(BufferLast = true)]
    private void TeleportPlayerObservers(Vector3 pos) => TeleportInternal(pos);

    [ServerRpc(RequireOwnership = false)]
    private void SetNicknameServer(string nickname)
    {
        Nickname.Value = string.IsNullOrWhiteSpace(nickname) ? $"Player_{OwnerId}" : nickname.Trim();
    }
}
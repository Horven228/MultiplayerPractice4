using FishNet.Object;
using UnityEngine;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private int _maxAmmo = 10;
    [SerializeField] private KeyCode _shootKey = KeyCode.Space;

    private PlayerNetwork _playerNet;
    private GameManager _gameManager;

    private void Start()
    {
        _gameManager = FindObjectOfType<GameManager>();
    }

    public override void OnStartNetwork()
    {
        _playerNet = GetComponent<PlayerNetwork>();
    }

    private void Update()
    {
        if (!base.IsOwner) return;
        if (_playerNet == null) return;
        if (!_playerNet.IsAlive.Value) return;

        // --- БЛОКИРОВКА СТРЕЛЬБЫ ---
        if (_gameManager == null || _gameManager.CurrentState.Value != GameManager.GameState.InProgress) return;

        // Ввод для стрельбы
        if (Input.GetKeyDown(_shootKey) && _playerNet.Ammo.Value > 0)
        {
            ShootServerRpc(_firePoint.position, _firePoint.forward);
        }

        // Ввод для перезарядки
        if (Input.GetKeyDown(KeyCode.R))
        {
            _playerNet.ReloadServerRpc();
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir)
    {
        // Проверка на сервере
        if (_gameManager == null || _gameManager.CurrentState.Value != GameManager.GameState.InProgress) return;

        if (!_playerNet.IsAlive.Value) return;
        if (_playerNet.Ammo.Value <= 0) return;

        _playerNet.Ammo.Value--;
        GameObject go = Instantiate(_projectilePrefab, pos + dir * 1.1f, Quaternion.LookRotation(dir));
        base.ServerManager.Spawn(go, base.Owner);
    }
}
using FishNet.Object;
using UnityEngine;

public class HealthPickup : NetworkBehaviour
{
    [SerializeField] private int _healAmount = 40;
    private PickupManager _manager;
    private Vector3 _spawnPosition;

    public void Init(PickupManager manager, Vector3 spawnPosition)
    {
        _manager = manager;
        _spawnPosition = spawnPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!base.IsServerInitialized) return;

        var player = other.GetComponent<PlayerNetwork>();

        if (player == null || !player.IsAlive.Value) return;
        if (player.HP.Value >= 100) return;

        player.Heal(_healAmount);

        if (_manager != null)
            _manager.OnPickedUp(_spawnPosition);

        base.ServerManager.Despawn(base.NetworkObject);
    }
}
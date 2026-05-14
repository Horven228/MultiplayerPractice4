using FishNet.Object;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 20f;
    [SerializeField] private int _damage = 20;

    public override void OnStartServer()
    {
        base.OnStartServer();
        Invoke(nameof(DespawnMe), 10f);
    }

    private void DespawnMe()
    {
        if (base.IsServerInitialized)
            base.ServerManager.Despawn(base.NetworkObject);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!base.IsServerInitialized) return;

        var target = other.GetComponent<PlayerNetwork>();

        // Попали в игрока, это не мы сами, и он жив
        if (target != null && target.Owner != base.Owner && target.IsAlive.Value)
        {
            // Вызываем TakeDamage, передавая пуле информацию об атакующем (base.Owner)
            target.TakeDamage(_damage, base.Owner);

            // Удаляем пулю
            base.ServerManager.Despawn(base.NetworkObject);
        }
    }
}
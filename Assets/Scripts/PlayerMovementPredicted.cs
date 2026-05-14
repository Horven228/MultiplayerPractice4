using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Transporting;
using UnityEngine;

public struct MoveData : IReplicateData
{
    public float Horizontal;
    public float Vertical;
    private uint _tick;

    public void Dispose() { }
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
}

public struct ReconcileData : IReconcileData
{
    public Vector3 Position;
    public Quaternion Rotation;
    private uint _tick;

    public void Dispose() { }
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
}

public class PlayerMovementPredicted : NetworkBehaviour
{
    [SerializeField] private float _speed = 5f;
    private CharacterController _cc;
    private PlayerNetwork _playerNet;
    private GameManager _gameManager; // Кэшируем ссылку на менеджер
    private bool _isTeleporting = false;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _playerNet = GetComponent<PlayerNetwork>();
    }

    private void Start()
    {
        // Находим менеджер игры на сцене
        _gameManager = FindObjectOfType<GameManager>();
    }

    public override void OnStartNetwork()
    {
        if (base.TimeManager != null)
            base.TimeManager.OnTick += OnTick;
    }

    public override void OnStopNetwork()
    {
        if (base.TimeManager != null)
            base.TimeManager.OnTick -= OnTick;
    }

    public override void CreateReconcile()
    {
        ReconcileData rd = new ReconcileData
        {
            Position = transform.position,
            Rotation = transform.rotation
        };
        Reconciliation(rd);
    }

    public void Teleport(Vector3 newPosition)
    {
        _isTeleporting = true;
        if (_cc != null) _cc.enabled = false;
        transform.position = newPosition;
        if (_cc != null) _cc.enabled = true;
        _isTeleporting = false;
    }

    private void OnTick()
    {
        if (_isTeleporting) return;

        // --- БЛОКИРОВКА ДВИЖЕНИЯ ---
        // Если менеджера нет или состояние игры НЕ "В процессе" — выходим
        if (_gameManager == null || _gameManager.CurrentState.Value != GameManager.GameState.InProgress)
        {
            // На сервере всё равно отправляем данные для примирения, чтобы игрок стоял на месте
            if (base.IsServerInitialized)
            {
                ReconcileData rd = new ReconcileData { Position = transform.position, Rotation = transform.rotation };
                Reconciliation(rd);
            }
            return;
        }

        if (base.IsOwner)
        {
            Reconciliation(default);
            MoveData md = new MoveData
            {
                Horizontal = Input.GetAxisRaw("Horizontal"),
                Vertical = Input.GetAxisRaw("Vertical")
            };
            Move(md);
        }
        else if (base.IsServerInitialized)
        {
            Move(default);
            ReconcileData rd = new ReconcileData
            {
                Position = transform.position,
                Rotation = transform.rotation
            };
            Reconciliation(rd);
        }
    }

    [Replicate]
    private void Move(MoveData md, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        if (_playerNet == null || !_playerNet.IsAlive.Value) return;
        if (_isTeleporting) return;

        Vector3 move = new Vector3(md.Horizontal, 0f, md.Vertical).normalized;
        if (_cc != null && _cc.enabled)
        {
            _cc.Move(move * _speed * (float)base.TimeManager.TickDelta);
        }
    }

    [Reconcile]
    private void Reconciliation(ReconcileData rd, Channel channel = Channel.Unreliable)
    {
        if (_isTeleporting) return;
        if (_cc != null) _cc.enabled = false;
        transform.position = rd.Position;
        transform.rotation = rd.Rotation;
        if (_cc != null) _cc.enabled = true;
    }
}
using FishNet.Object;
using UnityEngine;

public class PlayerCamera : NetworkBehaviour
{
    [SerializeField] private Vector3 _offset = new(0f, 8f, -6f);
    private Camera _cam;

    public override void OnStartNetwork()
    {
        if (!base.Owner.IsLocalClient)
        {
            this.enabled = false;
            return;
        }

        _cam = Camera.main;
        if (_cam == null) Debug.LogWarning("Основная камера не найдена!");
    }

    private void LateUpdate()
    {
        if (_cam == null) return;
        _cam.transform.position = transform.position + _offset;
        _cam.transform.LookAt(transform.position);
    }
}
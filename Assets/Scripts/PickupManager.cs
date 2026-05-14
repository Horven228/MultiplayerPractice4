using FishNet.Object;
using System.Collections;
using UnityEngine;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform[] _points;

    private void Start()
    {
        StartCoroutine(ServerStart());
    }

    private IEnumerator ServerStart()
    {
        var nm = FindObjectOfType<FishNet.Managing.NetworkManager>();
        while (nm == null || !nm.IsServer) yield return new WaitForSeconds(0.5f);

        foreach (var p in _points) Spawn(p.position);
    }

    public void OnPickedUp(Vector3 pos) => StartCoroutine(Respawn(pos));

    private IEnumerator Respawn(Vector3 pos)
    {
        yield return new WaitForSeconds(10f);
        Spawn(pos);
    }

    private void Spawn(Vector3 pos)
    {
        GameObject go = Instantiate(_prefab, pos, Quaternion.identity);
        go.GetComponent<HealthPickup>().Init(this, pos);
        FindObjectOfType<FishNet.Managing.NetworkManager>().ServerManager.Spawn(go);
    }
}
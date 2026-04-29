using FishNet;
using FishNet.Object;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _pickupPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    private List<Vector3> _availablePoints = new List<Vector3>();
    private bool _isSubscribed = false;

    private void Start()
    {
        if (InstanceFinder.ServerManager != null)
        {
            InstanceFinder.ServerManager.OnServerConnectionState += OnServerState;
            _isSubscribed = true;
        }

        foreach (var point in _spawnPoints)
            if (point != null)
                _availablePoints.Add(point.position);
    }

    private void OnDestroy()
    {
        if (_isSubscribed && InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnServerConnectionState -= OnServerState;
    }

    private void OnServerState(FishNet.Transporting.ServerConnectionStateArgs args)
    {
        if (args.ConnectionState == FishNet.Transporting.LocalConnectionState.Started)
        {
            foreach (var pos in _availablePoints)
                SpawnPickup(pos);
        }
    }

    public void OnPickedUp(Vector3 pos) => StartCoroutine(RespawnDelay(pos));

    private IEnumerator RespawnDelay(Vector3 pos)
    {
        yield return new WaitForSeconds(10f);

        if (_availablePoints.Contains(pos))
            SpawnPickup(pos);
    }

    private void SpawnPickup(Vector3 pos)
    {
        if (!InstanceFinder.ServerManager.Started) return;

        GameObject go = Instantiate(_pickupPrefab, pos, Quaternion.identity);
        var pickup = go.GetComponent<HealthPickup>();
        if (pickup != null)
            pickup.Init(this);

        InstanceFinder.ServerManager.Spawn(go);
    }
}
using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using System.Collections;

public class GameManager : NetworkBehaviour
{
    public enum GameState { WaitingForPlayers, InProgress, ShowingResults }

    [Header("Settings")]
    [SerializeField] private int _requiredPlayers = 2;
    [SerializeField] private float _matchDuration = 60f;

    [Header("Synced Variables")]
    public readonly SyncVar<GameState> CurrentState = new SyncVar<GameState>(GameState.WaitingForPlayers);
    public readonly SyncVar<float> Timer = new SyncVar<float>(0);
    public readonly SyncVar<int> PlayersCount = new SyncVar<int>(0);

    private void Update()
    {
        if (!IsServerInitialized) return;

        PlayersCount.Value = ServerManager.Clients.Count;

        if (CurrentState.Value == GameState.WaitingForPlayers && PlayersCount.Value >= _requiredPlayers)
        {
            StartMatch();
        }

        if (CurrentState.Value != GameState.InProgress) return;

        Timer.Value -= Time.deltaTime;
        if (Timer.Value <= 0)
        {
            EndMatch();
        }
    }

    private void StartMatch()
    {
        CurrentState.Value = GameState.InProgress;
        Timer.Value = _matchDuration;
        Debug.Log("Match Started!");
    }

    private void EndMatch()
    {
        CurrentState.Value = GameState.ShowingResults;
        StartCoroutine(ResetRoutine());
    }

    private IEnumerator ResetRoutine()
    {
        yield return new WaitForSeconds(7f);

        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("Respawn");

        foreach (var client in ServerManager.Clients.Values)
        {
            foreach (var obj in client.Objects)
            {
                if (obj.TryGetComponent(out PlayerNetwork pn))
                {
                    pn.HP.Value = 100;
                    pn.Score.Value = 0;
                    pn.IsAlive.Value = true;
                    if (obj.TryGetComponent(out PlayerShooting shooting))
                    {
                        shooting.Ammo.Value = 10;
                    }
                    if (spawnPoints != null && spawnPoints.Length > 0)
                    {
                        Vector3 randomSpot = spawnPoints[Random.Range(0, spawnPoints.Length)].transform.position;
                        pn.ForceTeleportRpc(randomSpot);
                    }
                }
            }
        }

        Timer.Value = _matchDuration;

        if (ServerManager.Clients.Count >= _requiredPlayers)
        {
            CurrentState.Value = GameState.InProgress;
            Debug.Log("[Server] New round started automatically!");
        }
        else
        {
            CurrentState.Value = GameState.WaitingForPlayers;
            Debug.Log("[Server] Returned to lobby. Not enough players.");
        }
    }
}
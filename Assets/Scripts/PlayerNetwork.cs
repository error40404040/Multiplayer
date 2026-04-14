using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PlayerNetwork : NetworkBehaviour
{
    public NetworkVariable<FixedString32Bytes> Nickname = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> HP = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> IsAlive = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
            MoveToPoint();
        }

        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;

        OnIsAliveChanged(true, IsAlive.Value);
    }

    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    private void MoveToPoint()
    {
        PlayerSpawnPoint[] points = Object.FindObjectsByType<PlayerSpawnPoint>(FindObjectsSortMode.None);
        Vector3 finalPos = new Vector3(Random.Range(-2, 2), 1, 0); 

        if (points.Length > 0)
        {
            finalPos = points[Random.Range(0, points.Length)].transform.position;
            finalPos += new Vector3(Random.Range(-0.5f, 0.5f), 0, Random.Range(-0.5f, 0.5f));
        }

        var cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        transform.position = finalPos;
        if (cc != null) cc.enabled = true;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        Nickname.Value = string.IsNullOrWhiteSpace(nickname) ? $"Player_{OwnerClientId}" : nickname.Trim();
    }

    private void OnHpChanged(int prev, int next)
    {
        if (!IsServer) return;
        if (next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnTimer());
        }
    }

    private IEnumerator RespawnTimer()
    {
        yield return new WaitForSeconds(3f);
        HP.Value = 100;
        GetComponent<PlayerShooting>().Ammo.Value = 30;
        IsAlive.Value = true;
    }

    private void OnIsAliveChanged(bool prev, bool isAlive)
    {
        Renderer[] rends = GetComponentsInChildren<Renderer>();
        foreach (var r in rends) r.enabled = isAlive;

        Canvas playerCanvas = GetComponentInChildren<Canvas>();
        if (playerCanvas != null) playerCanvas.enabled = isAlive;

        if (IsOwner)
        {
            var cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = isAlive;

            if (isAlive) MoveToPoint();
        }
    }
}
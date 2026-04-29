using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;
using System.Collections;

public class PlayerNetwork : NetworkBehaviour
{
    public readonly SyncVar<int> HP = new SyncVar<int>(100);
    public readonly SyncVar<bool> IsAlive = new SyncVar<bool>(true);
    public readonly SyncVar<string> Nickname = new SyncVar<string>("");

    [SerializeField] private GameObject _visualModel;
    [SerializeField] private GameObject _uiCanvas;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _nicknameText;

    private bool _isInitialized = false;
    private bool _isRespawning = false; 

    public override void OnStartNetwork()
    {
        HP.OnChange += OnHpChanged;
        Nickname.OnChange += OnNicknameChanged;
        IsAlive.OnChange += OnIsAliveChanged;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        HP.OnChange += OnHpChanged;
        Nickname.OnChange += OnNicknameChanged;
        IsAlive.OnChange += OnIsAliveChanged;

        if (base.IsOwner)
        {
            SetNicknameServerRpc(ConnectionUI.PlayerNickname);
        }

        UpdateHpUI(HP.Value);
        UpdateVisuals(IsAlive.Value);
        if (!string.IsNullOrEmpty(Nickname.Value)) UpdateNicknameUI(Nickname.Value);
    }

    private IEnumerator InitializeLocalPlayer()
    {
        yield return null;

        if (base.Owner.IsLocalClient && base.IsClientInitialized)
        {
            SetNicknameServerRpc(ConnectionUI.PlayerNickname);
            UpdateNicknameUI(ConnectionUI.PlayerNickname);
        }
    }

    public override void OnStopNetwork()
    {
        HP.OnChange -= OnHpChanged;
        Nickname.OnChange -= OnNicknameChanged;
        IsAlive.OnChange -= OnIsAliveChanged;
    }

    private void OnHpChanged(int prev, int next, bool asServer)
    {
        UpdateHpUI(next);

        if (asServer && next <= 0 && IsAlive.Value && !_isRespawning)
        {
            IsAlive.Value = false;
            _isRespawning = true;
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        if (base.IsServerInitialized)
        {
            GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("Respawn");
            Vector3 spawnPos = Vector3.up;
            if (spawnPoints.Length > 0)
            {
                spawnPos = spawnPoints[Random.Range(0, spawnPoints.Length)].transform.position;
            }

            ForceTeleportRpc(spawnPos);

            yield return new WaitForSeconds(3f);

            HP.Value = 100;
            if (TryGetComponent(out PlayerShooting shooting))
            {
                shooting.Ammo.Value = 10;
            }

            IsAlive.Value = true; 
            _isRespawning = false;
        }
    }

    private void OnIsAliveChanged(bool prev, bool next, bool asServer)
    {
        UpdateVisuals(next);
    }

    private void OnNicknameChanged(string prev, string next, bool asServer) => UpdateNicknameUI(next);

    private void UpdateHpUI(int value) { if (_hpText != null) _hpText.text = $"HP: {value}"; }

    private void UpdateNicknameUI(string value)
    {
        string finalName = string.IsNullOrEmpty(value) ? "Player" : value;
        if (_nicknameText != null) _nicknameText.text = finalName;
    }

    private void UpdateVisuals(bool isVisible)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
        {
            r.enabled = isVisible;
        }

        if (_uiCanvas != null)
            _uiCanvas.SetActive(isVisible);

        var cc = GetComponent<CharacterController>();
        if (cc != null)
            cc.enabled = isVisible;
    }

    [ServerRpc]
    public void SetNicknameServerRpc(string nickname)
    {
        if (!string.IsNullOrEmpty(nickname))
            Nickname.Value = nickname;
    }

    [ObserversRpc]
    public void ForceTeleportRpc(Vector3 newPos)
    {
        var cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        transform.position = newPos;

        if (cc != null) cc.enabled = true;
    }
}
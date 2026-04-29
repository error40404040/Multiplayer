using System.Collections; 
using FishNet.Object;
using TMPro;
using UnityEngine;

public class PlayerView : NetworkBehaviour
{
    [Header("Stats UI")]
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _ammoText;

    [Header("Death UI")]
    [SerializeField] private GameObject _respawnPanel;
    [SerializeField] private TMP_Text _timerText;      

    private PlayerNetwork _playerNetwork;
    private PlayerShooting _playerShooting;

    private void Awake()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();
        _playerShooting = GetComponent<PlayerShooting>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (_playerShooting != null)
        {
            _playerShooting.Ammo.OnChange += OnAmmoChanged;
            UpdateAmmoUI(_playerShooting.Ammo.Value);
        }

        if (_playerNetwork != null)
        {
            _playerNetwork.IsAlive.OnChange += OnIsAliveChanged;
        }
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        if (_playerShooting != null) _playerShooting.Ammo.OnChange -= OnAmmoChanged;
        if (_playerNetwork != null) _playerNetwork.IsAlive.OnChange -= OnIsAliveChanged;
    }

    private void OnIsAliveChanged(bool prev, bool next, bool asServer)
    {
        if (base.IsOwner && _respawnPanel != null)
        {
            _respawnPanel.SetActive(!next); 

            if (!next)
            {
                StopAllCoroutines();
                StartCoroutine(RespawnTimerRoutine());
            }
        }
    }

    private IEnumerator RespawnTimerRoutine()
    {
        float timeLeft = 3f;
        while (timeLeft > 0)
        {
            if (_timerText != null) _timerText.text = $"Respawning in: {timeLeft:F1}s";
            yield return null;
            timeLeft -= Time.deltaTime;
        }
    }

    private void OnAmmoChanged(int prev, int next, bool asServer) => UpdateAmmoUI(next);

    public void UpdateAmmoUI(int value) { if (_ammoText != null) _ammoText.text = $"Ammo: {value}"; }
    public void UpdateHpUI(int value) { if (_hpText != null) _hpText.text = $"HP: {value}"; }
    public void UpdateNicknameUI(string value) { if (_nicknameText != null) _nicknameText.text = value; }
}
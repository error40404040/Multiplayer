using System.Collections;
using Unity.Collections;
using Unity.Netcode;
using TMPro;
using UnityEngine;

public class PlayerView : NetworkBehaviour
{
    [Header("Network Scripts")]
    [SerializeField] private PlayerNetwork _playerNetwork;
    [SerializeField] private PlayerShooting _playerShooting;

    [Header("Stats UI")]
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _ammoText;

    [Header("Respawn UI")]
    [SerializeField] private GameObject _respawnPanel;
    [SerializeField] private TMP_Text _timerText;

    public override void OnNetworkSpawn()
    {
        _playerNetwork.Nickname.OnValueChanged += OnNicknameChanged;
        OnNicknameChanged(default, _playerNetwork.Nickname.Value);

        _playerNetwork.HP.OnValueChanged += OnHpChanged;
        OnHpChanged(0, _playerNetwork.HP.Value);

        _playerShooting.Ammo.OnValueChanged += OnAmmoChanged;
        OnAmmoChanged(0, _playerShooting.Ammo.Value);

        _playerNetwork.IsAlive.OnValueChanged += OnIsAliveChanged;
        OnIsAliveChanged(true, _playerNetwork.IsAlive.Value);
    }

    public override void OnNetworkDespawn()
    {
        if (_playerNetwork != null)
        {
            _playerNetwork.Nickname.OnValueChanged -= OnNicknameChanged;
            _playerNetwork.HP.OnValueChanged -= OnHpChanged;
            _playerNetwork.IsAlive.OnValueChanged -= OnIsAliveChanged;
        }

        if (_playerShooting != null)
        {
            _playerShooting.Ammo.OnValueChanged -= OnAmmoChanged;
        }
    }

    private void OnNicknameChanged(FixedString32Bytes oldValue, FixedString32Bytes newValue)
    {
        if (_nicknameText != null) _nicknameText.text = newValue.ToString();
    }

    private void OnHpChanged(int oldValue, int newValue)
    {
        if (_hpText != null) _hpText.text = $"HP: {newValue}";
    }

    private void OnAmmoChanged(int prev, int next)
    {
        if (_ammoText != null) _ammoText.text = $"Ammo: {next}";
    }

    private void OnIsAliveChanged(bool prev, bool isAliveNow)
    {
        if (IsOwner && _respawnPanel != null)
        {
            _respawnPanel.SetActive(!isAliveNow);

            if (!isAliveNow) 
            {
                StopAllCoroutines(); 
                StartCoroutine(ClientTimerRoutine());
            }
        }
    }

    private IEnumerator ClientTimerRoutine()
    {
        float timeLeft = 3f;
        while (timeLeft > 0)
        {
            if (_timerText != null) _timerText.text = $"Respawning in: {timeLeft:F1}s";
            yield return null;
            timeLeft -= Time.deltaTime;
        }
    }
}
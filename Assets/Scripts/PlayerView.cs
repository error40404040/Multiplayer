using System.Collections;
using FishNet.Object;
using TMPro;
using FishNet;
using UnityEngine;

public class PlayerView : NetworkBehaviour
{
    [Header("Stats UI")]
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _ammoText;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _matchTimerText;

    [Header("Death UI")]
    [SerializeField] private GameObject _respawnPanel;
    [SerializeField] private TMP_Text _timerText;

    [Header("Game State UI")]
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private TMP_Text _lobbyStatusText;
    [SerializeField] private GameObject _resultsPanel;
    [SerializeField] private TMP_Text _resultsText;

    private PlayerNetwork _playerNetwork;
    private PlayerShooting _playerShooting;
    private GameManager _gameManager;

    private void Awake()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();
        _playerShooting = GetComponent<PlayerShooting>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!base.IsOwner)
        {
            if (_lobbyPanel != null) _lobbyPanel.SetActive(false);
            if (_resultsPanel != null) _resultsPanel.SetActive(false);
            if (_respawnPanel != null) _respawnPanel.SetActive(false);
        }

        if (_playerShooting != null)
        {
            _playerShooting.Ammo.OnChange += OnAmmoChanged;
            UpdateAmmoUI(_playerShooting.Ammo.Value);
        }

        if (_playerNetwork != null)
        {
            _playerNetwork.IsAlive.OnChange += OnIsAliveChanged;
            _playerNetwork.Score.OnChange += OnScoreChanged;
            UpdateScoreUI(_playerNetwork.Score.Value);
        }

        _gameManager = Object.FindAnyObjectByType<GameManager>();
        if (_gameManager != null)
        {
            _gameManager.CurrentState.OnChange += OnGameStateChanged;
            _gameManager.PlayersCount.OnChange += OnPlayersCountChanged;
            _gameManager.Timer.OnChange += OnMatchTimerChanged;
            OnMatchTimerChanged(0, _gameManager.Timer.Value, false);

            HandleGameStateChange(_gameManager.CurrentState.Value);
            UpdateLobbyUI(_gameManager.PlayersCount.Value);
        }


    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        if (_playerShooting != null) _playerShooting.Ammo.OnChange -= OnAmmoChanged;
        if (_playerNetwork != null)
        {
            _playerNetwork.IsAlive.OnChange -= OnIsAliveChanged;
            _playerNetwork.Score.OnChange -= OnScoreChanged;
        }
        if (_gameManager != null)
        {
            _gameManager.CurrentState.OnChange -= OnGameStateChanged;
            _gameManager.PlayersCount.OnChange -= OnPlayersCountChanged;
            _gameManager.Timer.OnChange -= OnMatchTimerChanged;
        }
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

    private void OnGameStateChanged(GameManager.GameState prev, GameManager.GameState next, bool asServer)
    {
        HandleGameStateChange(next);
    }

    private void HandleGameStateChange(GameManager.GameState state)
    {
        if (!base.IsOwner) return;

        if (_lobbyPanel != null) _lobbyPanel.SetActive(state == GameManager.GameState.WaitingForPlayers);
        if (_resultsPanel != null) _resultsPanel.SetActive(state == GameManager.GameState.ShowingResults);

        if (state == GameManager.GameState.ShowingResults && _resultsText != null)
        {
            _resultsText.text = $"MATCH OVER!\nYour Score: {_playerNetwork.Score.Value}";
        }
    }

    private void OnPlayersCountChanged(int prev, int next, bool asServer)
    {
        UpdateLobbyUI(next);
    }

    private void UpdateLobbyUI(int count)
    {
        if (_lobbyStatusText != null)
            _lobbyStatusText.text = $"Waiting for players: {count} / 2";
    }

    private void OnMatchTimerChanged(float prev, float next, bool asServer)
    {
        if (_matchTimerText != null)
        {
            int minutes = Mathf.FloorToInt(next / 60F);
            int seconds = Mathf.FloorToInt(next - minutes * 60);

            if (next <= 0)
            {
                _matchTimerText.text = "0:00";
            }
            else
            {
                _matchTimerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
            }
        }
    }
    public void ExitToMenu()
    {
        if (InstanceFinder.ClientManager != null && InstanceFinder.ClientManager.Started)
        {
            InstanceFinder.ClientManager.StopConnection();
        }

        if (InstanceFinder.ServerManager != null && InstanceFinder.ServerManager.Started)
        {
            InstanceFinder.ServerManager.StopConnection(true);
        }
    }

    private void OnAmmoChanged(int prev, int next, bool asServer) => UpdateAmmoUI(next);
    private void OnScoreChanged(int prev, int next, bool asServer) => UpdateScoreUI(next);

    public void UpdateAmmoUI(int value) { if (_ammoText != null) _ammoText.text = $"Ammo: {value}"; }
    public void UpdateHpUI(int value) { if (_hpText != null) _hpText.text = $"HP: {value}"; }
    public void UpdateNicknameUI(string value) { if (_nicknameText != null) _nicknameText.text = value; }
    public void UpdateScoreUI(int value) { if (_scoreText != null) _scoreText.text = $"Score: {value}"; }
}
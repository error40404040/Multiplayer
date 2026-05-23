using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Connection;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : NetworkBehaviour
{
    [Header("Ammo Settings")]
    public readonly SyncVar<int> Ammo = new SyncVar<int>(10);
    [SerializeField] private int _maxAmmo = 10;

    [Header("Firing Settings")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.5f;

    private float _nextShotTime;
    private PlayerNetwork _playerNetwork;
    private GameManager _gameManager;
    private float _lastRequestTime;
    private const float REQUEST_COOLDOWN = 0.1f;

    private void Awake()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();
    }

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        _gameManager = Object.FindAnyObjectByType<GameManager>();

        if (base.Owner.IsLocalClient && _playerNetwork != null)
        {
            _playerNetwork.IsAlive.OnChange += OnAliveChanged;
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (base.Owner.IsLocalClient && _playerNetwork != null)
        {
            enabled = _playerNetwork.IsAlive.Value;
        }
    }

    private void OnAliveChanged(bool prev, bool next, bool asServer)
    {
        if (!next && base.Owner.IsLocalClient)
            enabled = false;
        else if (next && base.Owner.IsLocalClient)
            enabled = true;
    }

    private void Update()
    {
        if (!base.Owner.IsLocalClient) return;
        if (!_playerNetwork.IsAlive.Value) return;
        if (_playerNetwork.HP.Value <= 0) return;

        if (_gameManager == null || _gameManager.CurrentState.Value != GameManager.GameState.InProgress) return;

        if (Time.time < _lastRequestTime + REQUEST_COOLDOWN) return;

        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame) && Ammo.Value > 0)
        {
            _lastRequestTime = Time.time;
            ShootServerRpc(_firePoint.position, _firePoint.forward);
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir)
    {
        if (_gameManager == null || _gameManager.CurrentState.Value != GameManager.GameState.InProgress) return;

        if (Time.time < _nextShotTime + _cooldown) return;
        if (Ammo.Value <= 0) return;
        if (!_playerNetwork.IsAlive.Value) return;
        if (_playerNetwork.HP.Value <= 0) return;

        _nextShotTime = Time.time;
        Ammo.Value--;

        GameObject go = Instantiate(_projectilePrefab, pos, Quaternion.LookRotation(dir));
        var projectile = go.GetComponent<Projectile>();
        if (projectile != null)
            projectile.SetOwner(base.Owner);

        base.Spawn(go, base.Owner);
    }

    public override void OnStopNetwork()
    {
        if (_playerNetwork != null && base.Owner.IsLocalClient)
        {
            _playerNetwork.IsAlive.OnChange -= OnAliveChanged;
        }
    }
}
using FishNet.Connection;
using FishNet.Object;
using System.Linq;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 18f;
    [SerializeField] private int _damage = 25;
    [SerializeField] private float _lifeTime = 5f;

    private NetworkConnection _owner;
    private bool _hasHit = false;
    private float _spawnTime;

    public void SetOwner(NetworkConnection owner) => _owner = owner;

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        _spawnTime = Time.time;
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);

        if (base.IsServerInitialized && Time.time - _spawnTime >= _lifeTime)
        {
            if (!_hasHit)
            {
                _hasHit = true;
                base.Despawn();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!base.IsServerInitialized) return;
        if (_hasHit) return;

        var target = other.GetComponent<PlayerNetwork>();
        if (target != null)
        {
            if (_owner != null && target.Owner.ClientId == _owner.ClientId) return;

            if (!target.IsAlive.Value) return;

            _hasHit = true;
            target.HP.Value = Mathf.Max(0, target.HP.Value - _damage);
            if (target.HP.Value <= 0)
            {
                if (_owner.Objects.Count > 0)
                {
                    var shooterNetwork = _owner.Objects.First().GetComponent<PlayerNetwork>();
                    if (shooterNetwork != null) shooterNetwork.Score.Value++;
                }
            }

            base.Despawn();
        }
    }
}
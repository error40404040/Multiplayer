using FishNet.Object;
using UnityEngine;

public class HealthPickup : NetworkBehaviour
{
    [SerializeField] private int _healAmount = 30;
    private PickupManager _manager;
    private bool _isPickedUp = false;

    public void Init(PickupManager manager) => _manager = manager;

    private void OnTriggerEnter(Collider other)
    {
        if (!base.IsServerInitialized) return;
        if (_isPickedUp) return;

        var player = other.GetComponent<PlayerNetwork>();
        if (player != null && player.IsAlive.Value && player.HP.Value < 100)
        {
            _isPickedUp = true;
            int newHp = Mathf.Min(100, player.HP.Value + _healAmount);
            player.HP.Value = newHp;

            if (_manager != null)
                _manager.OnPickedUp(transform.position);

            base.Despawn();
        }
    }
}
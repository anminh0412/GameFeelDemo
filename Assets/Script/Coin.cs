using UnityEngine;

public class Coin : Interactable
{
    [SerializeField] private int value = 1;

    protected override void OnInteract(GameObject other)
    {
        if (other.TryGetComponent<PlayerController>(out var player))
            player.TriggerCoin();

        Destroy(gameObject);
    }
}


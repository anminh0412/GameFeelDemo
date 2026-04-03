using UnityEngine;

public class Obstacle : Interactable
{
    [SerializeField] private int damage = 1;

    protected override void OnInteract(GameObject other)
    {
        if (other.TryGetComponent<PlayerController>(out var player))
            player.TriggerObstacle(damage);
    }
}


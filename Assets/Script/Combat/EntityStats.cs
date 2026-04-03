using UnityEngine;

[CreateAssetMenu(fileName = "EntityStats", menuName = "Combat/EntityStats")]
public class EntityStats : ScriptableObject
{
    [Header("Health")]
    public int maxHealth = 100;

    [Header("Attack")]
    public int damage = 10;
    public float attackRange = 1.5f;
    public LayerMask targetLayer;

    [Header("Hit Reaction")]
    public float knockbackForce = 5f;
    public float invincibilityDuration = 0.5f;
}

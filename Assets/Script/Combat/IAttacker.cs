using UnityEngine;

public interface IAttacker
{
    void Attack(float stunDuration = 0f, float knockbackForce = -1f, Vector3? customDirection = null);
    void OnAttackInput();
    void OnAttackReleased();
    int GetDamage();
}

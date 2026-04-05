using UnityEngine;
using UnityEngine.Events;

public class AttackComponent : EntityComponent, IAttacker
{
    public UnityEvent OnAttackStarted;
    public UnityEvent OnAttackEnded;

    private bool _isAttacking;

    public bool IsAttacking => _isAttacking;

    public void OnAttackInput()
    {
    }

    public void OnAttackReleased()
    {
    }

    public override void ResetState()
    {
        base.ResetState();
        _isAttacking = false;
    }

    public void Attack(float stunDuration = 0f, float knockbackForce = -1f, Vector3? customDirection = null)
    {
        if (_isAttacking || Stats == null) return;
        AttackWithDamage(Stats.damage, stunDuration, knockbackForce, customDirection);
    }

    public void Attack(int damageOverride, float stunDuration = 0f, float knockbackForce = -1f, Vector3? customDirection = null)
    {
        if (_isAttacking || Stats == null) return;
        AttackWithDamage(damageOverride, stunDuration, knockbackForce, customDirection);
    }

    private void AttackWithDamage(int damage, float stunDuration, float knockbackForce, Vector3? customDirection)
    {
        _isAttacking = true;

        HitData hitDataTemplate = new HitData
        {
            damage         = damage,
            knockbackForce = knockbackForce < 0f ? Stats.knockbackForce : knockbackForce,
            stunDuration   = stunDuration,
            instigator     = gameObject
        };

        if (customDirection.HasValue)
        {
            hitDataTemplate.hitDirection = customDirection.Value;
        }

        OnAttackStarted?.Invoke();
        PerformHitDetection(hitDataTemplate, customDirection.HasValue);
        _isAttacking = false;
        OnAttackEnded?.Invoke();
    }

    public int GetDamage()
    {
        return Stats != null ? Stats.damage : 0;
    }

    private void PerformHitDetection(HitData hitDataTemplate, bool useCustomDirection)
    {
        Vector3 origin = transform.position + transform.right * Stats.attackRange * 0.5f;
        Collider[] hits = Physics.OverlapSphere(origin, Stats.attackRange * 0.5f, Stats.targetLayer);
        foreach (Collider col in hits)
        {
            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable != null)
            {
                DealDamageTo(damageable, col.transform, hitDataTemplate, useCustomDirection);
            }
        }
    }

    public void DealDamageTo(IDamageable target, Transform targetTransform, HitData hitDataTemplate, bool useCustomDirection)
    {
        HitData finalHitData = hitDataTemplate;
        if (!useCustomDirection)
        {
            finalHitData.hitDirection = (targetTransform.position - transform.position).normalized;
        }
        
        target.BeHit(finalHitData);
    }

    private void OnDrawGizmosSelected()
    {
        if (Stats == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.right * Stats.attackRange * 0.5f, Stats.attackRange * 0.5f);
    }
}

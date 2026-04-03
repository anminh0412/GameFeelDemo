using Other;
using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : EntityComponent, IDamageable
{
    public UnityEvent<int, int> OnHealthChanged;
    public UnityEvent<HitData> OnHit;
    public UnityEvent OnDeath;

    private int _currentHealth;

    public bool IsAlive => _currentHealth > 0;
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => Stats != null ? Stats.maxHealth : 0;

    public override void Initialize(EntityController controller, EntityStats stats)
    {
        base.Initialize(controller, stats);
        _currentHealth = stats != null ? stats.maxHealth : 0;
    }

    public override void ResetState()
    {
        base.ResetState();
        _currentHealth = MaxHealth;
    }

    public void BeHit(HitData hitData)
    {
        if (!IsAlive) return;

        DealDamage(hitData.damage);
        OnHit?.Invoke(hitData);

        if (!IsAlive)
            Die();
    }

    public void DealDamage(int amount)
    {
        if (!IsAlive) return;

        int previous = _currentHealth;
        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        OnHealthChanged?.Invoke(previous, _currentHealth);
    }

    public void Heal(int amount)
    {
        if (!IsAlive) return;

        int previous = _currentHealth;
        _currentHealth = Mathf.Min(MaxHealth, _currentHealth + amount);
        OnHealthChanged?.Invoke(previous, _currentHealth);
    }

    public void SetHealth(int value)
    {
        int previous = _currentHealth;
        _currentHealth = Mathf.Clamp(value, 0, MaxHealth);
        OnHealthChanged?.Invoke(previous, _currentHealth);

        if (!IsAlive)
            Die();
    }

    public void Die()
    {
        gameObject.Despawn(1, callback: () =>
        {
            Controller.ResetEntity();
            OnDeath?.Invoke();
        });
    }
}

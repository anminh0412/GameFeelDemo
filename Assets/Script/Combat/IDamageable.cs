public interface IDamageable
{
    void BeHit(HitData hitData);
    void Die();
    bool IsAlive { get; }
}

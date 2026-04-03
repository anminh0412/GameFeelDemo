using UnityEngine;
using UnityEngine.Events;

public class HitReactionComponent : EntityComponent
{
    public UnityEvent<HitData> OnHitReaction;
    public UnityEvent OnInvincibilityStart;
    public UnityEvent OnInvincibilityEnd;

    private bool _isInvincible;
    private float _invincibilityTimer;
    private HealthComponent _health;
    private JuiceHitReaction _juice;

    public bool IsInvincible => _isInvincible;

    public override void Initialize(EntityController controller, EntityStats stats)
    {
        base.Initialize(controller, stats);
        
        _health = GetComponent<HealthComponent>();
        if (_health != null)
        {
            _health.OnHit.AddListener(ReactToHit);
        }

        _juice = GetComponent<JuiceHitReaction>();
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.OnHit.RemoveListener(ReactToHit);
        }
    }

    public override void ResetState()
    {
        base.ResetState();
        SetInvincibility(false);
    }

    private void Update()
    {
        if (_isInvincible)
        {
            _invincibilityTimer -= Time.deltaTime;
            if (_invincibilityTimer <= 0f)
            {
                _isInvincible = false;
                OnInvincibilityEnd?.Invoke();
            }
        }
    }

    public void ReactToHit(HitData hitData)
    {
        if (_isInvincible) return;

        OnHitReaction?.Invoke(hitData);
        ApplyKnockback(hitData);

        if (hitData.stunDuration > 0f && Controller != null)
        {
            Controller.ApplyStun(hitData.stunDuration);
        }

        if (_juice != null)
        {
            _juice.PlayJuiceEffect(hitData);
        }

        StartInvincibility();
    }

    public void ApplyKnockback(HitData hitData)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(hitData.hitDirection * hitData.knockbackForce, ForceMode.Impulse);
        }
    }

    public void StartInvincibility()
    {
        float duration = Stats != null ? Stats.invincibilityDuration : 0f;
        _isInvincible = true;
        _invincibilityTimer = duration;
        OnInvincibilityStart?.Invoke();
    }

    public void SetInvincibility(bool value)
    {
        _isInvincible = value;
        if (value)
        {
            _invincibilityTimer = Stats != null ? Stats.invincibilityDuration : 0f;
            OnInvincibilityStart?.Invoke();
        }
        else
        {
            OnInvincibilityEnd?.Invoke();
        }
    }
}

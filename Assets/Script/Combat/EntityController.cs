using UnityEngine;

public class EntityController : MonoBehaviour
{
    public EntityStats stats;

    public bool IsStunned { get; private set; }
    private float _stunTimer;

    private void Awake()
    {
        EntityComponent[] components = GetComponentsInChildren<EntityComponent>(includeInactive: true);
        foreach (EntityComponent component in components)
        {
            component.Initialize(this, stats);
        }
    }

    private void Update()
    {
        if (IsStunned)
        {
            _stunTimer -= Time.deltaTime;
            if (_stunTimer <= 0f)
            {
                IsStunned = false;
            }
        }
    }

    public void ApplyStun(float duration)
    {
        IsStunned = true;
        if (duration > _stunTimer)
        {
            _stunTimer = duration;
        }
    }

    /// <summary>
    /// Phương thức gọi khi Object được hồi sinh từ Object Pool, giúp clear toàn bộ bộ đếm thời gian, máu, trạng thái.
    /// </summary>
    public void ResetEntity()
    {
        IsStunned = false;
        _stunTimer = 0f;

        EntityComponent[] components = GetComponentsInChildren<EntityComponent>(includeInactive: true);
        foreach (EntityComponent component in components)
        {
            component.ResetState();
        }
    }
}

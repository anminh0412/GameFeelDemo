using UnityEngine;

public abstract class EntityComponent : MonoBehaviour
{
    public EntityStats Stats { get; private set; }
    public EntityController Controller { get; private set; }

    public virtual void Initialize(EntityController controller, EntityStats stats)
    {
        Controller = controller;
        Stats = stats;
    }

    public virtual void ResetState()
    {
    }
}

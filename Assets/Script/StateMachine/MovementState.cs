public abstract class MovementState
{
    protected Movement player;
    protected StateMachine stateMachine;

    public MovementState(Movement player, StateMachine stateMachine)
    {
        this.player = player;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}


public class StateMachine
{
    public MovementState CurrentState { get; private set; }

    public void Initialize(MovementState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(MovementState newState)
    {
        if (CurrentState == newState) return;
        
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}


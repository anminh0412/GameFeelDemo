using UnityEngine;

public class PlayerSprintState : MovementState
{
    private float startTime;
    private Vector3 dashDirection;

    public PlayerSprintState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        startTime = Time.time;
        
        
        dashDirection = player.transform.right;

        
        player.RB.useGravity = false;
        Vector3 vel = player.RB.linearVelocity;
        vel.y = 0;
        player.RB.linearVelocity = vel;
    }

    public override void LogicUpdate()
    {
        
        if (Time.time - startTime >= player.sprintDuration)
        {
            if (player.IsGrounded)
                stateMachine.ChangeState(player.GroundedState);
            else
                stateMachine.ChangeState(player.AirState);
        }
    }

    public override void PhysicsUpdate()
    {
        
        player.RB.linearVelocity = dashDirection * player.sprintSpeed;
    }

    public override void Exit()
    {
        
        player.RB.useGravity = true;
        player.SprintCooldownTimer = player.sprintCooldown;

        
        Vector3 vel = player.RB.linearVelocity;
        vel.x = 0;
        player.RB.linearVelocity = vel;
    }
}


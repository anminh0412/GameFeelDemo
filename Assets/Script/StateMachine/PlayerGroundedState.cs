using UnityEngine;

public class PlayerGroundedState : MovementState
{
    public PlayerGroundedState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        player.ResetJumpCount();
        player.CoyoteTimeCounter = player.coyoteTime;
        
        if (!player.WasGrounded)
        {
            player.InteractWithGround();
        }
    }

    public override void LogicUpdate()
    {
        player.CoyoteTimeCounter = player.coyoteTime;

        if (player.HasBufferedJump && !player.IsChargingShot)
        {
            stateMachine.ChangeState(player.AirState);
            player.Jump(Vector3.up * player.jumpForce);
            return;
        }

        if (!player.IsGrounded)
        {
            stateMachine.ChangeState(player.AirState);
        }
    }

    public override void PhysicsUpdate()
    {
        player.ApplyMovementVelocity();
    }
}


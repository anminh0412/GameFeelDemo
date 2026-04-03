using UnityEngine;

public class PlayerLedgeClimbState : MovementState
{
    private bool isExiting;

    public PlayerLedgeClimbState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        isExiting = false;
        player.ResetJumpCount(); 
        player.ConsumeJumpBuffer();

        
        player.RB.linearVelocity = Vector3.zero;
        player.RB.useGravity = false;

        
        if (player.handTransform != null)
        {
            
            
        }
    }

    public override void LogicUpdate()
    {
        if (isExiting) return;

        
        if (player.CurrentWallEdgeHit == null)
        {
            isExiting = true;
            stateMachine.ChangeState(player.AirState);
            return;
        }

        
        if (player.HasBufferedJump && !player.IsChargingShot)
        {
            isExiting = true;
            stateMachine.ChangeState(player.AirState);
            
            
            player.WallJumpLockoutTimer = player.wallJumpLockoutTime;

            Vector3 jumpDir = Vector3.up * player.jumpForce - player.transform.right * player.backwardPushForce;
            player.Jump(jumpDir);
            return;
        }

        
        if (player.MoveInputY < -0.5f && !player.IsChargingShot)
        {
            isExiting = true;
            stateMachine.ChangeState(player.AirState);
            
            Vector3 vel = player.RB.linearVelocity;
            vel.y = -player.fastFallForce;
            player.RB.linearVelocity = vel;
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        
        Vector3 vel = player.RB.linearVelocity;
        vel.y = -player.ledgeClimbSlideSpeed;
        vel.x = 0; 
        player.RB.linearVelocity = vel;
    }

    public override void Exit()
    {
        player.RB.useGravity = true; 
        player.LedgeClimbCooldownTimer = player.ledgeClimbCooldown;
    }
}


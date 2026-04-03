using UnityEngine;

public class PlayerAirState : MovementState
{
    private bool _blockForward;

    public PlayerAirState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        _blockForward = false;
        
    }

    public override void LogicUpdate()
    {
        
        player.CoyoteTimeCounter -= Time.deltaTime;
        if (player.CoyoteTimeCounter <= 0f && player.JumpCount == 0)
        {
            player.JumpCount = 1; 
        }

        
        _blockForward = false;
        if (player.CurrentWallEdgeHit != null)
        {
            if (player.LedgeClimbCooldownTimer <= 0f)
            {
                
                if (player.RB.linearVelocity.y <= 0f || Mathf.Abs(player.MoveInputX) > 0.1f)
                {
                    stateMachine.ChangeState(player.LedgeClimbState);
                    return;
                }
            }
            else
            {
                
                _blockForward = true;
            }
        }
        
        else if (player.IsWallAhead)
        {
            _blockForward = true;
        }

        
        if (player.MoveInputY < -0.5f && !player.IsChargingShot)
        {
            Vector3 vel = player.RB.linearVelocity;
            vel.y = -player.fastFallForce;
            player.RB.linearVelocity = vel;
            
            
            player.JumpCount = player.maxJumpCount;
        }

        
        if (player.HasBufferedJump && !player.IsChargingShot)
        {
            bool canJump = player.CoyoteTimeCounter > 0f || player.JumpCount < player.maxJumpCount;
            if (canJump)
            {
                player.Jump(Vector3.up * player.jumpForce);
            }
        }

        
        if (player.IsGrounded && player.RB.linearVelocity.y <= 0f)
        {
            stateMachine.ChangeState(player.GroundedState);
        }
    }

    public override void PhysicsUpdate()
    {
        
        
        if (player.WallJumpLockoutTimer <= 0f)
        {
            player.ApplyMovementVelocity();

            
            
            if (_blockForward)
            {
                float facingDir = player.transform.right.x; 
                Vector3 vel = player.RB.linearVelocity;
                if (facingDir > 0f && vel.x > 0f)
                    vel.x = 0f;
                else if (facingDir < 0f && vel.x < 0f)
                    vel.x = 0f;
                player.RB.linearVelocity = vel;
            }
        }
        
        if (GameConfig.Instance != null && GameConfig.Instance.UseFeel)
        {
            player.ExecuteJumpGravity();
        }
    }
}


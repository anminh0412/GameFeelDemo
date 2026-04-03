using UnityEngine;

public class PlayerLedgeClimbState : MovementState
{
    private bool isExiting;

    public PlayerLedgeClimbState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        isExiting = false;
        player.ResetJumpCount(); // Thưởng lại Jump để bung từ tường
        player.ConsumeJumpBuffer();

        // Freeze physics
        player.RB.linearVelocity = Vector3.zero;
        player.RB.useGravity = false;

        // Bắt dính mép tường chính xác
        if (player.handTransform != null)
        {
            // Vector3 offsetToMove = player.CurrentWallEdgeHit.climbPoint.position - player.handTransform.position;
            // player.transform.position += offsetToMove;
        }
    }

    public override void LogicUpdate()
    {
        if (isExiting) return;

        // 0. Nếu trượt xuống hết tường (không còn chạm wall edge) -> Rơi tự do
        if (player.CurrentWallEdgeHit == null)
        {
            isExiting = true;
            stateMachine.ChangeState(player.AirState);
            return;
        }

        // 1. Khách nhấn Jump -> Nhảy văng chéo lùi
        if (player.HasBufferedJump && !player.IsChargingShot)
        {
            isExiting = true;
            stateMachine.ChangeState(player.AirState);
            
            // Khóa Input một khoảnh khắc ngắn để Impulse vật lý đẩy lực người chơi ra sau hoàn toàn mà không bị MoveInput ghi đè bằng 0
            player.WallJumpLockoutTimer = player.wallJumpLockoutTime;

            Vector3 jumpDir = Vector3.up * player.jumpForce - player.transform.right * player.backwardPushForce;
            player.Jump(jumpDir);
            return;
        }

        // 2. Khách nhấn Xuống (S) -> Thả rơi tự do nhanh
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
        // Trượt chậm xuống khi đang bám tường
        Vector3 vel = player.RB.linearVelocity;
        vel.y = -player.ledgeClimbSlideSpeed;
        vel.x = 0; 
        player.RB.linearVelocity = vel;
    }

    public override void Exit()
    {
        player.RB.useGravity = true; // Hồi phục gravity
        player.LedgeClimbCooldownTimer = player.ledgeClimbCooldown;
    }
}

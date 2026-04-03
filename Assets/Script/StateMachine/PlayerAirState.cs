using UnityEngine;

public class PlayerAirState : MovementState
{
    private bool _blockForward;

    public PlayerAirState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        _blockForward = false;
        // Coyote time starts decreasing in LogicUpdate
    }

    public override void LogicUpdate()
    {
        // 1. Cập nhật Coyote Time
        player.CoyoteTimeCounter -= Time.deltaTime;
        if (player.CoyoteTimeCounter <= 0f && player.JumpCount == 0)
        {
            player.JumpCount = 1; // Rơi xuống vực mất quyền First Jump
        }

        // 2. Chuyển Ledge Grab State nếu trúng Wall Edge
        _blockForward = false;
        if (player.CurrentWallEdgeHit != null)
        {
            if (player.LedgeClimbCooldownTimer <= 0f)
            {
                // Tránh bám mép liên tục khi mới nhảy giật lùi ra
                if (player.RB.linearVelocity.y <= 0f || Mathf.Abs(player.MoveInputX) > 0.1f)
                {
                    stateMachine.ChangeState(player.LedgeClimbState);
                    return;
                }
            }
            else
            {
                // Còn trong cooldown → chặn di chuyển về hướng trước mặt để tránh conflict với tường
                _blockForward = true;
            }
        }

        // 3. Fast Fall (Đang trên không mà nhấn 'S' thì lao mạnh xuống đất)
        if (player.MoveInputY < -0.5f && !player.IsChargingShot)
        {
            Vector3 vel = player.RB.linearVelocity;
            vel.y = -player.fastFallForce;
            player.RB.linearVelocity = vel;
            
            // Hủy luôn quyền Double Jump (chặn không cho nhảy tiếp khi đang ghim đầu rơi xuống)
            player.JumpCount = player.maxJumpCount;
        }

        // 4. Xử lý Jump Air
        if (player.HasBufferedJump && !player.IsChargingShot)
        {
            bool canJump = player.CoyoteTimeCounter > 0f || player.JumpCount < player.maxJumpCount;
            if (canJump)
            {
                player.Jump(Vector3.up * player.jumpForce);
            }
        }

        // 5. Rơi chạm đất
        if (player.IsGrounded && player.RB.linearVelocity.y <= 0f)
        {
            stateMachine.ChangeState(player.GroundedState);
        }
    }

    public override void PhysicsUpdate()
    {
        // Tạm tha quyền ghi đè vận tốc (Input Lock) trong thoáng chốc nếu nhân vật vừa wall-jump
        // Để quán tính vật lý (Impulse ngược) có thể bay ra sau
        if (player.WallJumpLockoutTimer <= 0f)
        {
            player.ApplyMovementVelocity();

            // Nếu đang trong cooldown climb mà vẫn chạm tường trước mặt:
            // Clamp velocity X về 0 nếu đang di chuyển về phía trước mặt (tránh bị ép vào tường đứng yên)
            if (_blockForward)
            {
                float facingDir = player.transform.right.x; // +1 hoặc -1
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

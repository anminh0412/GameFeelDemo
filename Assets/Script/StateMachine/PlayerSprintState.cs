using UnityEngine;

public class PlayerSprintState : MovementState
{
    private float startTime;
    private Vector3 dashDirection;

    public PlayerSprintState(Movement player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        startTime = Time.time;
        
        // Luôn lướt theo hướng đang nhìn (transform.right trong code của bạn)
        dashDirection = player.transform.right;

        // Khóa độ cao: Tắt trọng lực và triệt tiêu vận tốc Y
        player.RB.useGravity = false;
        Vector3 vel = player.RB.linearVelocity;
        vel.y = 0;
        player.RB.linearVelocity = vel;
    }

    public override void LogicUpdate()
    {
        // Chuyển state sau khi hết thời gian lướt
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
        // Gán vận tốc lướt cố định theo hướng đã chọn
        player.RB.linearVelocity = dashDirection * player.sprintSpeed;
    }

    public override void Exit()
    {
        // Bật lại trọng lực và kích hoạt Cooldown
        player.RB.useGravity = true;
        player.SprintCooldownTimer = player.sprintCooldown;

        // Triệt tiêu vận tốc lướt khi thoát state để tránh bị trượt quá đà (tùy chọn)
        Vector3 vel = player.RB.linearVelocity;
        vel.x = 0;
        player.RB.linearVelocity = vel;
    }
}

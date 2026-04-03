using UnityEngine;

public class EnemyMovement : EntityComponent
{
    private float minX;
    private float maxX;
    public float speed = 3f;
    private float currentDirection = 1f;

    /// <summary>
    /// Gán giá trị giới hạn di chuyển và hướng bắt đầu cho Enemy.
    /// </summary>
    public void Setup(float minX, float maxX, float startDirection)
    {
        this.minX = minX;
        this.maxX = maxX;
        // Đảm bảo hướng chỉ là 1 (phải) hoặc -1 (trái)
        this.currentDirection = startDirection >= 0 ? 1f : -1f;
    }

    private void Update()
    {
        if (Controller != null && Controller.IsStunned) return;

        // Di chuyển liên tục theo trục X
        transform.Translate(Vector3.right * currentDirection * speed * Time.deltaTime, Space.World);

        // Kiểm tra ngưỡng và đảo ngược hướng nếu chạm ngưỡng
        if (transform.position.x >= maxX && currentDirection > 0)
        {
            currentDirection = -1f;
        }
        else if (transform.position.x <= minX && currentDirection < 0)
        {
            currentDirection = 1f;
        }
    }
}

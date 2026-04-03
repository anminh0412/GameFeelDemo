using UnityEngine;

public class PlayerController : Movement
{
    [SerializeField] private int maxHealth = 3;

    private int _health;

    protected override void Start()
    {
        base.Start();
        _health = maxHealth;
    }

    public void TriggerCoin()      => OnCoin();
    public void TriggerObstacle(int damage)
    {
        _health -= damage;

        if (_health <= 0)
        {
            OnDead();
            Respawn();
        }
        else
        {
            OnObstacle();
        }
    }

    private void Respawn()
    {
        _health = maxHealth;

        Transform startPoint = GameConfig.Instance?.StartPoint;
        if (startPoint != null)
            transform.position = startPoint.position;

        // ResetState();
    }

    protected virtual void OnCoin()     { }
    protected virtual void OnObstacle() { }
    protected virtual void OnDead()     { }
}

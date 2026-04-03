using Other;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Properties")]
    public GameObject enemyPrefab;
    public float spawnInterval = 3f;

    [Header("Movement Bounds")]
    public Transform minBounds;
    public Transform maxBounds;
    [Tooltip("Hướng di chuyển ban đầu của enemy khi spawn. 1 là qua phải, -1 là qua trái.")]
    public float spawnDirection = 1f; 

    private float timer = 0f;
    private GameObject currentEnemy;
    private HealthComponent _currentHealthComp;

    private void Update()
    {
        // Nêu enemy hiện tại vẫn còn sống thì ngừng timer và không spawn mới
        if (currentEnemy != null && currentEnemy.activeInHierarchy)
        {
            // Kiểm tra IsAlive nếu có HealthComponent
            if (_currentHealthComp != null)
            {
                if (_currentHealthComp.IsAlive) return;
            }
            else
            {
                // Nếu không có HealthComponent thì coi như activeInHierarchy = còn sống
                return;
            }
        }

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            return;
        }

        // Spawn ở vị trí hiện tại của Spawner
        currentEnemy = enemyPrefab.Spawn(transform.position, Quaternion.identity);
        _currentHealthComp = currentEnemy.GetComponent<HealthComponent>();
        // Lấy component EnemyMovement và gán logic minX, maxX
        EnemyMovement movement = currentEnemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            float minPosX = minBounds != null ? minBounds.position.x : transform.position.x - 5f;
            float maxPosX = maxBounds != null ? maxBounds.position.x : transform.position.x + 5f;

            // Chắc chắn giá trị min bé hơn max kể cả khi reference bị ngược
            float actualMinX = Mathf.Min(minPosX, maxPosX);
            float actualMaxX = Mathf.Max(minPosX, maxPosX);

            movement.Setup(actualMinX, actualMaxX, spawnDirection);
        }
        currentEnemy.gameObject.SetActive(true);
    }
}

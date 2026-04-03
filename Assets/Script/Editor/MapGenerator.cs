using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class MapGenerator
{
    const string GROUND_PATH   = "Assets/Prefab/Ground.prefab";
    const string PLAYER_PATH   = "Assets/Prefab/Player.prefab";
    const string COIN_PATH     = "Assets/Prefab/Coin.prefab";
    const string OBSTACLE_PATH = "Assets/Prefab/Obstacle.prefab";


    static readonly (Vector2 pos, Vector2 scale)[] GroundLayout = new[]
    {
        (new Vector2(-9f, -3f), new Vector2(2f, 1f)),
        (new Vector2(-7f, -3f), new Vector2(2f, 1f)),
        (new Vector2(-5f, -3f), new Vector2(2f, 1f)),
        (new Vector2(-3f, -3f), new Vector2(2f, 1f)),
        (new Vector2(-1f, -3f), new Vector2(2f, 1f)),
        (new Vector2( 1f, -3f), new Vector2(2f, 1f)),
        (new Vector2( 3f, -3f), new Vector2(2f, 1f)),
        (new Vector2( 5f, -3f), new Vector2(2f, 1f)),
        (new Vector2( 7f, -3f), new Vector2(2f, 1f)),
        (new Vector2( 9f, -3f), new Vector2(2f, 1f)),

        (new Vector2(-6f,  0f), new Vector2(2f, 1f)),
        (new Vector2(-4f,  0f), new Vector2(2f, 1f)),
        (new Vector2(-2f,  0f), new Vector2(2f, 1f)),

        (new Vector2( 1f,  2f), new Vector2(2f, 1f)),
        (new Vector2( 3f,  2f), new Vector2(2f, 1f)),
        (new Vector2( 5f,  2f), new Vector2(2f, 1f)),

        (new Vector2(-3f,  4f), new Vector2(2f, 1f)),
        (new Vector2(-1f,  4f), new Vector2(2f, 1f)),

        (new Vector2( 7f,  1f), new Vector2(2f, 1f)),

        (new Vector2(-8f,  3f), new Vector2(2f, 1f)),
    };

    static readonly Vector2[] CoinPositions = new[]
    {
        new Vector2(-8f, -2f),
        new Vector2(-4f, -2f),
        new Vector2( 0f, -2f),
        new Vector2( 6f, -2f),
        new Vector2(-6f,  1f),
        new Vector2(-2f,  1f),
        new Vector2( 2f,  3f),
        new Vector2( 5f,  3f),
        new Vector2(-2f,  5f),
        new Vector2( 7f,  2f),
    };

    static readonly Vector2[] ObstaclePositions = new[]
    {
        new Vector2(-6f, -2f),
        new Vector2(-2f, -2f),
        new Vector2( 2f, -2f),
        new Vector2( 8f, -2f),
        new Vector2(-5f,  1f),
        new Vector2(-3f,  1f),
        new Vector2( 1f,  3f),
        new Vector2( 4f,  3f),
        new Vector2(-1f,  5f),
        new Vector2(-8f,  4f),
    };

    [MenuItem("Tools/Generate Sample Map")]
    static void GenerateMap()
    {
        var groundPrefab   = AssetDatabase.LoadAssetAtPath<GameObject>(GROUND_PATH);
        var playerPrefab   = AssetDatabase.LoadAssetAtPath<GameObject>(PLAYER_PATH);
        var coinPrefab     = AssetDatabase.LoadAssetAtPath<GameObject>(COIN_PATH);
        var obstaclePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(OBSTACLE_PATH);

        if (groundPrefab == null || playerPrefab == null || coinPrefab == null || obstaclePrefab == null)
        {
            Debug.LogError("[MapGenerator] Không tìm thấy một hoặc nhiều prefab. Kiểm tra đường dẫn Assets/Prefab/");
            return;
        }

        var scene = SceneManager.GetActiveScene();

        ClearGroup("=== Ground ===");
        ClearGroup("=== Player ===");
        ClearGroup("=== Coins ===");
        ClearGroup("=== Obstacles ===");

        var groundRoot   = new GameObject("=== Ground ===");
        var coinRoot     = new GameObject("=== Coins ===");
        var obstacleRoot = new GameObject("=== Obstacles ===");

        foreach (var (pos, scale) in GroundLayout)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(groundPrefab);
            go.transform.SetParent(groundRoot.transform);
            go.transform.position   = new Vector3(pos.x, pos.y, 0f);
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        }

        var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        player.name = "=== Player ===";
        player.transform.position = new Vector3(-9f, -1.5f, 0f);

        for (int i = 0; i < CoinPositions.Length; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
            go.name = $"Coin_{i + 1:00}";
            go.transform.SetParent(coinRoot.transform);
            go.transform.position = new Vector3(CoinPositions[i].x, CoinPositions[i].y, 0f);
        }

        for (int i = 0; i < ObstaclePositions.Length; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(obstaclePrefab);
            go.name = $"Obstacle_{i + 1:00}";
            go.transform.SetParent(obstacleRoot.transform);
            go.transform.position = new Vector3(ObstaclePositions[i].x, ObstaclePositions[i].y, 0f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[MapGenerator] ✅ Map generated: 20 grounds, 1 player, 10 coins, 10 obstacles.");
    }

    static void ClearGroup(string name)
    {
        var found = GameObject.Find(name);
        if (found != null) Object.DestroyImmediate(found);
    }
}


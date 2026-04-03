using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Other
{
    using System;
    using Object = UnityEngine.Object;

    public static class PoolHelper
    {
        private static Dictionary<string, Queue<object>> pools = new Dictionary<string, Queue<object>>();
        private static Transform poolRoot;

        private static Transform PoolRoot
        {
            get
            {
                if (poolRoot == null)
                {
                    var rootObj = new GameObject("[PoolRoot]");
                    poolRoot = rootObj.transform;
                }
                return poolRoot;
            }
        }

        public static GameObject Spawn(this GameObject prefab, Vector3 position = default, Quaternion rotation = default,
            Transform parent = null)
        {
            if (prefab == null)
            {
                Debug.LogError("Prefab is null!");
                return null;
            }

            string poolKey = prefab.name;
            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            Queue<object> pool = pools[poolKey];
            GameObject obj;

            if (pool.Count > 0)
            {
                obj = pool.Dequeue() as GameObject;
                if (obj != null)
                {
                    obj.transform.SetParent(parent ?? PoolRoot, false);
                    obj.transform.SetPositionAndRotation(position, rotation);
                    obj.SetActive(true);
                }
                else
                {
                    obj = Object.Instantiate(prefab, position, rotation, parent ?? PoolRoot);
                }
            }
            else
            {
                obj = Object.Instantiate(prefab, position, rotation, parent ?? PoolRoot);
            }

            return obj;
        }

        public static T Spawn<T>(this GameObject prefab, Vector3 position = default, Quaternion rotation = default, Transform parent = null)
            where T : Behaviour
        {
            if (prefab == null)
            {
                Debug.LogError("Prefab is null!");
                return null;
            }

            string poolKey = prefab.name;
            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            Queue<object> pool = pools[poolKey];
            GameObject obj;

            if (pool.Count > 0)
            {
                obj = pool.Dequeue() as GameObject;
                if (obj != null)
                {
                    obj.transform.SetParent(parent ?? PoolRoot, false);
                    obj.transform.SetPositionAndRotation(position, rotation);
                    obj.SetActive(true);
                }
                else
                {
                    obj = Object.Instantiate(prefab, position, rotation, parent ?? PoolRoot);
                }
            }
            else
            {
                obj = Object.Instantiate(prefab, position, rotation, parent ?? PoolRoot);
            }

            T result = obj.GetComponent<T>();
            if (result == null)
            {
                result = obj.AddComponent<T>();
                if (result == null)
                {
                    Debug.LogError($"Failed to add component of type {typeof(T).Name} to spawned object!");
                    Object.Destroy(obj);
                }
            }

            return result;
        }

        public static T Spawn<T>(this T prefabComponent, Vector3 position = default, Quaternion rotation = default, Transform parent = null)
            where T : Behaviour
        {
            if (prefabComponent == null)
            {
                Debug.LogError("Prefab component is null!");
                return null;
            }

            GameObject prefab = prefabComponent.gameObject;
            string poolKey = prefab.name;

            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            Queue<object> pool = pools[poolKey];
            GameObject obj;

            if (pool.Count > 0)
            {
                obj = pool.Dequeue() as GameObject;
                if (obj != null)
                {
                    obj.transform.SetParent(parent ?? PoolRoot, false);
                    obj.transform.SetPositionAndRotation(position, rotation);
                    obj.SetActive(true);
                }
                else
                {
                    obj = Object.Instantiate(prefab, position, rotation, parent ?? PoolRoot);
                }
            }
            else
            {
                obj = Object.Instantiate(prefab, position, rotation, parent ?? PoolRoot);
            }

            T result = obj.GetComponent<T>();
            if (result == null)
            {
                result = obj.AddComponent<T>();
                if (result == null)
                {
                    Debug.LogError($"Failed to add component of type {typeof(T).Name} to spawned object!");
                    Object.Destroy(obj);
                }
            }

            return result;
        }

        public static void Despawn<T>(this T obj) where T : Behaviour
        {
            if (obj == null)
            {
                Debug.LogWarning("Trying to despawn a null object.");
                return;
            }

            GameObject go = obj.gameObject;
            string poolKey = go.name.Replace("(Clone)", "").Trim();

            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            go.SetActive(false);
            go.transform.SetParent(PoolRoot);
            pools[poolKey].Enqueue(go);
        }
        
        public static async void Despawn<T>(this T obj, float delay) where T : Behaviour
        {
            if (obj == null)
            {
                Debug.LogWarning("Trying to despawn a null object.");
                return;
            }

            await UniTask.WaitForSeconds(delay);

            GameObject go      = obj.gameObject;
            string     poolKey = go.name.Replace("(Clone)", "").Trim();

            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            go.SetActive(false);
            go.transform.SetParent(PoolRoot);
            pools[poolKey].Enqueue(go);
        }

        public static void Despawn(this GameObject obj)
        {
            if (obj == null)
            {
                Debug.LogWarning("Trying to despawn a null GameObject.");
                return;
            }

            string poolKey = obj.name.Replace("(Clone)", "").Trim();

            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            obj.SetActive(false);
            obj.transform.SetParent(PoolRoot);
            pools[poolKey].Enqueue(obj);
        }
        public static async void Despawn(this GameObject obj, float delay, Action callback = null)
        {
            if (obj == null)
            {
                Debug.LogWarning("Trying to despawn a null GameObject.");
                return;
            }

            await UniTask.WaitForSeconds(delay);

            string poolKey = obj.name.Replace("(Clone)", "").Trim();

            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }

            obj.SetActive(false);
            obj.transform.SetParent(PoolRoot);
            pools[poolKey].Enqueue(obj);
            callback?.Invoke();
        }
        public static async UniTask DeSpawn(this GameObject obj, float delay = 0f)
        {
            if (obj == null)
            {
                Debug.LogWarning("Cannot despawn null object!");
                return;
            }

            string poolKey = obj.name.Replace("(Clone)", "").Trim();

            if (delay > 0)
            {
                await UniTask.Delay((int)(delay * 1000));
            }

            obj.SetActive(false);
            obj.transform.SetParent(PoolRoot);

            if (!pools.ContainsKey(poolKey))
            {
                pools[poolKey] = new Queue<object>();
            }
            pools[poolKey].Enqueue(obj);

            Debug.Log($"Despawned {poolKey} to pool");
        }

        public static void ClearPool()
        {
            foreach (var pool in pools.Values)
            {
                while (pool.Count > 0)
                {
                    GameObject obj = pool.Dequeue() as GameObject;
                    if (obj != null) Object.Destroy(obj);
                }
            }
            pools.Clear();

            if (poolRoot != null)
            {
                Object.Destroy(poolRoot.gameObject);
                poolRoot = null;
            }

            Debug.Log("All pools cleared");
        }
    }
}


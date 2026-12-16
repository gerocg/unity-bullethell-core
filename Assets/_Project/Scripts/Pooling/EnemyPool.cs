using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using BulletHell.Combat;

namespace BulletHell.Pooling
{
    public class EnemyPool : MonoBehaviour
    {
        [SerializeField] private int defaultCapacity = 15;
        [SerializeField] private int maxSize = 60;

        private readonly Dictionary<EnemyController, ObjectPool<EnemyController>> _pools = new();

        public EnemyController Get(EnemyController prefab, Vector2 position)
        {
            if (!_pools.TryGetValue(prefab, out var pool))
            {
                pool = CreatePoolForPrefab(prefab);
                _pools[prefab] = pool;
            }

            EnemyController enemy = pool.Get();
            enemy.transform.SetPositionAndRotation(position, Quaternion.identity);
            return enemy;
        }

        private ObjectPool<EnemyController> CreatePoolForPrefab(EnemyController prefab)
        {
            ObjectPool<EnemyController> pool = null;

            pool = new ObjectPool<EnemyController>(
                createFunc: () =>
                {
                    EnemyController instance = Instantiate(prefab, transform);
                    instance.SetReturnPool(() => pool.Release(instance));
                    return instance;
                },
                actionOnGet: enemy => enemy.gameObject.SetActive(true),
                actionOnRelease: enemy =>
                {
                    if (enemy != null)
                        enemy.gameObject.SetActive(false);
                },
                actionOnDestroy: enemy =>
                {
                    if (enemy != null)
                        Destroy(enemy.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );

            return pool;
        }

        private void OnDestroy()
        {
            foreach (var pool in _pools.Values)
            {
                pool.Clear();
            }
            _pools.Clear();
        }
    }
}
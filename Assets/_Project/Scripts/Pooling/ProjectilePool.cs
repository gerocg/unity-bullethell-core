using UnityEngine;
using UnityEngine.Pool;
using BulletHell.Combat;

namespace BulletHell.Pooling
{
    public class ProjectilePool : MonoBehaviour
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private int defaultCapacity = 50;
        [SerializeField] private int maxSize = 300;

        private ObjectPool<Projectile> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<Projectile>(
                createFunc: CreateProjectile,
                actionOnGet: OnGetProjectile,
                actionOnRelease: OnReleaseProjectile,
                actionOnDestroy: OnDestroyProjectile,
                collectionCheck: true,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }

        private Projectile CreateProjectile()
        {
            Projectile proj = Instantiate(projectilePrefab, transform);
            return proj;
        }

        private void OnGetProjectile(Projectile proj)
        {
            proj.gameObject.SetActive(true);
        }

        private void OnReleaseProjectile(Projectile proj)
        {
            proj.gameObject.SetActive(false);
        }

        private void OnDestroyProjectile(Projectile proj)
        {
            if (proj != null)
            {
                Destroy(proj.gameObject);
            }
        }

        private void OnDestroy()
        {
            _pool?.Clear();
        }

        public void SpawnProjectile(Vector2 position, Vector2 direction, float speed, float maxLifetime = 3f)
        {
            Projectile proj = _pool.Get();
            proj.Initialize(position, direction, speed, maxLifetime, _pool.Release);
        }
    }
}
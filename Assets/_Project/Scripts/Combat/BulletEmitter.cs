using UnityEngine;
using BulletHell.Data;
using BulletHell.Pooling;

namespace BulletHell.Combat
{
    public class BulletEmitter : MonoBehaviour
    {
        [SerializeField] private BulletPatternSO pattern;
        [SerializeField] private ProjectilePool enemyBulletPool;
        [SerializeField] private bool autoFire = true;

        private float _fireTimer;
        private float _currentSpinAngle;

        public void SetPool(ProjectilePool pool) => enemyBulletPool = pool;
        public void SetPattern(BulletPatternSO newPattern) => pattern = newPattern;

        private void Update()
        {
            if (!autoFire || pattern == null || enemyBulletPool == null) return;

            _currentSpinAngle += pattern.angularSpinSpeed * Time.deltaTime;
            _fireTimer -= Time.deltaTime;

            if (_fireTimer <= 0f)
            {
                FirePattern();
                _fireTimer = pattern.fireRate;
            }
        }

        public void FirePattern()
        {
            if (pattern.bulletCount == 1)
            {
                SpawnAtAngle(pattern.startAngleOffset + _currentSpinAngle);
                return;
            }

            bool isFullCircle = Mathf.Approximately(pattern.spreadAngle, 360f);
            float step = isFullCircle
                ? pattern.spreadAngle / pattern.bulletCount
                : pattern.spreadAngle / (pattern.bulletCount - 1);

            float initialAngle = pattern.startAngleOffset + _currentSpinAngle - (pattern.spreadAngle * 0.5f);

            for (int i = 0; i < pattern.bulletCount; i++)
            {
                float angle = initialAngle + (step * i);
                SpawnAtAngle(angle);
            }
        }

        private void SpawnAtAngle(float angleInDegrees)
        {
            float rad = (angleInDegrees - 90f) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            enemyBulletPool.SpawnProjectile(transform.position, direction, pattern.bulletSpeed, pattern.bulletLifetime);
        }
    }
}
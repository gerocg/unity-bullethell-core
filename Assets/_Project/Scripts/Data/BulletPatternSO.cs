using UnityEngine;

namespace BulletHell.Data
{
    [CreateAssetMenu(fileName = "NewBulletPattern", menuName = "BulletHell/Bullet Pattern")]
    public class BulletPatternSO : ScriptableObject
    {
        [Header("Geometry")]
        [Min(1)] public int bulletCount = 5;
        [Range(0f, 360f)] public float spreadAngle = 60f;
        public float startAngleOffset = 0f;

        [Header("Timing & Spin")]
        public float fireRate = 0.8f;
        public float angularSpinSpeed = 0f; // Grados por segundo (0 = estático, >0 = espiral)

        [Header("Projectile")]
        public float bulletSpeed = 6f;
        public float bulletLifetime = 5f;
    }
}
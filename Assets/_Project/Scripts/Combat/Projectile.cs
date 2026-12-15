using System;
using UnityEngine;

namespace BulletHell.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private int damage = 1;

        private Vector2 _direction;
        private float _speed;
        private float _lifeTimer;
        private Action<Projectile> _onReturnToPool;

        public void Initialize(Vector2 position, Vector2 direction, float speed, float maxLifetime, Action<Projectile> returnCallback)
        {
            transform.position = position;
            _direction = direction.normalized;
            _speed = speed;
            _lifeTimer = maxLifetime;
            _onReturnToPool = returnCallback;
        }

        private void Update()
        {
            transform.Translate(_direction * (_speed * Time.deltaTime), Space.World);

            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f)
            {
                ReturnToPool();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(damage);
                ReturnToPool();
            }
        }

        public void ReturnToPool()
        {
            if (!gameObject.activeInHierarchy) return;
            _onReturnToPool?.Invoke(this);
        }
    }
}
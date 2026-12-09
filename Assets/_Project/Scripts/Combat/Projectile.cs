using System;
using UnityEngine;

namespace BulletHell.Combat
{
    public class Projectile : MonoBehaviour
    {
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

        public void ReturnToPool()
        {
            if (!gameObject.activeInHierarchy) return;
            _onReturnToPool?.Invoke(this);
        }
    }
}
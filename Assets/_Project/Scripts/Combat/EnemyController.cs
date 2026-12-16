using System;
using UnityEngine;

namespace BulletHell.Combat
{
    public enum EnemyMovementPattern
    {
        StraightDown,
        SineWaveZigZag,
        StopAndHover 
    }

    [RequireComponent(typeof(Health))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private int scoreValue = 100;

        [Header("Movement Behavior")]
        [SerializeField] private EnemyMovementPattern movementPattern = EnemyMovementPattern.StraightDown;
        [SerializeField] private float targetY = 2.5f;       // Para StopAndHover
        [SerializeField] private float waveFrequency = 3f;   // Para SineWaveZigZag
        [SerializeField] private float waveAmplitude = 1.5f; // Para SineWaveZigZag
        [SerializeField] private bool strafeWhenStopped = false; // Boss se mueve de lado a lado

        private Health _health;
        private Action<EnemyController, bool> _onFinished;
        private Action _returnToPool;
        private bool _isReleased;
        private float _spawnX;
        private float _aliveTimer;

        public int ScoreValue => scoreValue;

        private void Awake()
        {
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _isReleased = false;
            _aliveTimer = 0f;
            _health.OnDied += HandleDeath;
        }

        private void OnDisable()
        {
            _health.OnDied -= HandleDeath;
        }

        public void SetReturnPool(Action returnCallback) => _returnToPool = returnCallback;

        public void Initialize(Vector2 spawnPosition, Action<EnemyController, bool> onFinishedCallback)
        {
            transform.position = spawnPosition;
            _spawnX = spawnPosition.x;
            _onFinished = onFinishedCallback;
            _health.ResetHealth();
        }

        private void Update()
        {
            _aliveTimer += Time.deltaTime;

            switch (movementPattern)
            {
                case EnemyMovementPattern.StraightDown:
                    transform.Translate(Vector2.down * (moveSpeed * Time.deltaTime), Space.World);
                    break;

                case EnemyMovementPattern.SineWaveZigZag:
                    float newY = transform.position.y - (moveSpeed * Time.deltaTime);
                    float newX = _spawnX + Mathf.Sin(_aliveTimer * waveFrequency) * waveAmplitude;
                    transform.position = new Vector2(Mathf.Clamp(newX, -2.3f, 2.3f), newY);
                    break;

                case EnemyMovementPattern.StopAndHover:
                    if (transform.position.y > targetY)
                    {
                        transform.Translate(Vector2.down * (moveSpeed * Time.deltaTime), Space.World);
                    }
                    else if (strafeWhenStopped)
                    {
                        float bossX = Mathf.Sin(_aliveTimer * 1.2f) * 1.8f;
                        transform.position = new Vector2(bossX, transform.position.y);
                    }
                    break;
            }

            if (transform.position.y < -6f)
            {
                Finish(killedByPlayer: false);
            }
        }

        private void HandleDeath() => Finish(killedByPlayer: true);

        private void Finish(bool killedByPlayer)
        {
            if (_isReleased) return;
            _isReleased = true;

            _onFinished?.Invoke(this, killedByPlayer);

            if (_returnToPool != null)
                _returnToPool.Invoke();
            else
                gameObject.SetActive(false);
        }
    }
}
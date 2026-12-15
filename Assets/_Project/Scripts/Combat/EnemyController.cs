using System;
using UnityEngine;

namespace BulletHell.Combat
{
    [RequireComponent(typeof(Health))]
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private int scoreValue = 100;
        [SerializeField] private bool stopAtY = false;
        [SerializeField] private float targetY = 2.5f;

        private Health _health;
        private Action<EnemyController, bool> _onFinished; // (enemigo, murióPorJugador)

        public int ScoreValue => scoreValue;

        private void Awake()
        {
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _health.OnDied += HandleDeath;
        }

        private void OnDisable()
        {
            _health.OnDied -= HandleDeath;
        }

        public void Initialize(Vector2 spawnPosition, Action<EnemyController, bool> onFinishedCallback)
        {
            transform.position = spawnPosition;
            _onFinished = onFinishedCallback;
        }

        private void Update()
        {
            if (stopAtY && transform.position.y <= targetY)
            {
                // Se queda en posición disparando (ideal para Mini-Bosses y Bosses)
                return;
            }

            transform.Translate(Vector2.down * (moveSpeed * Time.deltaTime), Space.World);

            // Si sale por abajo de la cámara sin morir, termina su ciclo sin dar puntos
            if (transform.position.y < -6f)
            {
                _onFinished?.Invoke(this, false);
                gameObject.SetActive(false);
            }
        }

        private void HandleDeath()
        {
            _onFinished?.Invoke(this, true);
            gameObject.SetActive(false);
        }
    }
}
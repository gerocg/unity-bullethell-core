using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BulletHell.Combat;
using BulletHell.Data;
using BulletHell.Pooling;

namespace BulletHell.Core
{
    public class WaveManager : MonoBehaviour
    {
        [Header("Phases (1 to 9)")]
        [SerializeField] private List<WaveConfigSO> phases;
        [SerializeField] private ProjectilePool enemyBulletPool;

        [Header("Spawn Bounds")]
        [SerializeField] private float minSpawnX = -2.3f;
        [SerializeField] private float maxSpawnX = 2.3f;
        [SerializeField] private float spawnY = 5.5f;

        public event Action<int, string> OnPhaseStarted;
        public event Action<PhaseRewardType> OnPhaseCompletedWithReward;
        public event Action<int> OnScoreAdded;

        private int _currentPhaseIndex = 0;
        private int _activeEnemies = 0;
        private bool _waitingForUpgradeSelection = false;

        private void Start()
        {
            StartCoroutine(RunGameLoop());
        }

        public void NotifyUpgradeSelected()
        {
            _waitingForUpgradeSelection = false;
        }

        private IEnumerator RunGameLoop()
        {
            // Fases 1 a 9 (Campaña estructurada)
            while (_currentPhaseIndex < phases.Count)
            {
                WaveConfigSO currentPhase = phases[_currentPhaseIndex];
                OnPhaseStarted?.Invoke(_currentPhaseIndex + 1, currentPhase.phaseName);

                yield return StartCoroutine(SpawnWaveEnemies(currentPhase));

                // Esperar a que mueran o salgan todos los enemigos comunes
                yield return new WaitUntil(() => _activeEnemies == 0);

                // Spawnear el Mini-Boss o Boss Grande de la fase
                if (currentPhase.bossPrefab != null)
                {
                    SpawnEnemy(currentPhase.bossPrefab, new Vector2(0f, spawnY));
                    yield return new WaitUntil(() => _activeEnemies == 0);
                }

                // Disparar evento para abrir la UI de mejoras (Vampire Survivors)
                _waitingForUpgradeSelection = true;
                OnPhaseCompletedWithReward?.Invoke(currentPhase.rewardType);

                // Esperar hasta que el jugador elija su mejora
                yield return new WaitUntil(() => !_waitingForUpgradeSelection);

                _currentPhaseIndex++;
            }

            // Fase 10+: Modo Infinito hasta morir
            int endlessWave = 10;
            while (true)
            {
                OnPhaseStarted?.Invoke(endlessWave, $"Modo Infinito - Oleada {endlessWave}");
                WaveConfigSO template = phases[UnityEngine.Random.Range(0, phases.Count)];

                yield return StartCoroutine(SpawnWaveEnemies(template, extraCount: endlessWave - 9));
                yield return new WaitUntil(() => _activeEnemies == 0);

                if (template.bossPrefab != null)
                {
                    SpawnEnemy(template.bossPrefab, new Vector2(0f, spawnY));
                    yield return new WaitUntil(() => _activeEnemies == 0);
                }

                endlessWave++;
                yield return new WaitForSeconds(1.5f);
            }
        }

        private IEnumerator SpawnWaveEnemies(WaveConfigSO config, int extraCount = 0)
        {
            int total = config.enemyCount + extraCount;
            for (int i = 0; i < total; i++)
            {
                float randomX = UnityEngine.Random.Range(minSpawnX, maxSpawnX);
                SpawnEnemy(config.enemyPrefab, new Vector2(randomX, spawnY));
                yield return new WaitForSeconds(config.spawnInterval);
            }
        }

        private void SpawnEnemy(EnemyController prefab, Vector2 position)
        {
            // Nota: Para el siguiente paso de optimización podemos pasarlo a ObjectPool<EnemyController>
            EnemyController instance = Instantiate(prefab, position, Quaternion.identity);
            _activeEnemies++;

            if (instance.TryGetComponent<BulletEmitter>(out var emitter))
            {
                emitter.SetPool(enemyBulletPool);
            }

            instance.Initialize(position, OnEnemyFinished);
        }

        private void OnEnemyFinished(EnemyController enemy, bool killedByPlayer)
        {
            _activeEnemies = Mathf.Max(0, _activeEnemies - 1);
            if (killedByPlayer)
            {
                OnScoreAdded?.Invoke(enemy.ScoreValue);
            }
        }
    }
}
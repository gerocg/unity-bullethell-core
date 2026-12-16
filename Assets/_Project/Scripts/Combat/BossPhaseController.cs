using UnityEngine;
using BulletHell.Data;

namespace BulletHell.Combat
{
    [RequireComponent(typeof(Health), typeof(BulletEmitter))]
    public class BossPhaseController : MonoBehaviour
    {
        [SerializeField] private BulletPatternSO phase1Pattern;
        [SerializeField] private BulletPatternSO phase2EnragedPattern;
        [SerializeField, Range(0.1f, 0.9f)] private float enrageHealthRatio = 0.5f;

        private Health _health;
        private BulletEmitter _emitter;
        private bool _enraged;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _emitter = GetComponent<BulletEmitter>();
        }

        private void OnEnable()
        {
            _enraged = false;
            _emitter.SetPattern(phase1Pattern); // Asegurate de tener un setter público en BulletEmitter
            _health.OnHealthChanged += CheckPhaseTransition;
        }

        private void OnDisable()
        {
            _health.OnHealthChanged -= CheckPhaseTransition;
        }

        private void CheckPhaseTransition(int current, int max)
        {
            if (!_enraged && (float)current / max <= enrageHealthRatio)
            {
                _enraged = true;
                _emitter.SetPattern(phase2EnragedPattern);
            }
        }
    }
}
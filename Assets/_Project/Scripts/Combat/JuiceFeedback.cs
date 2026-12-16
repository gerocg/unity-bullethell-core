using System.Collections;
using UnityEngine;
using BulletHell.Core;

namespace BulletHell.Combat
{
    [RequireComponent(typeof(Health))]
    public class JuiceFeedback : MonoBehaviour
    {
        [Header("Hit Flash")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color hitColor = Color.white;
        [SerializeField] private float flashDuration = 0.08f;

        [Header("Death Explosion")]
        [SerializeField] private ParticleSystem explosionPrefab;
        [SerializeField] private float cameraShakeIntensity = 0.15f;
        [SerializeField] private float cameraShakeDuration = 0.15f;

        private Health _health;
        private Color _originalColor;
        private int _lastHealth;
        private Coroutine _flashRoutine;

        private void Awake()
        {
            _health = GetComponent<Health>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null) _originalColor = spriteRenderer.color;
        }

        private void OnEnable()
        {
            _lastHealth = _health.MaxHealth;
            if (spriteRenderer != null) spriteRenderer.color = _originalColor;

            _health.OnHealthChanged += HandleDamaged;
            _health.OnDied += HandleExplosion;
        }

        private void OnDisable()
        {
            _health.OnHealthChanged -= HandleDamaged;
            _health.OnDied -= HandleExplosion;
        }

        private void HandleDamaged(int current, int max)
        {
            if (current < _lastHealth && current > 0 && spriteRenderer != null)
            {
                if (_flashRoutine != null) StopCoroutine(_flashRoutine);
                _flashRoutine = StartCoroutine(FlashWhite());
            }
            _lastHealth = current;
        }

        private IEnumerator FlashWhite()
        {
            spriteRenderer.color = hitColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = _originalColor;
        }

        private void HandleExplosion()
        {
            if (explosionPrefab != null)
            {
                var vfx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                Destroy(vfx.gameObject, 1.5f);
            }

            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(cameraShakeIntensity, cameraShakeDuration);
            }
        }
    }
}
using System.Collections;
using UnityEngine;

namespace BulletHell.Core
{
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }
        private Vector3 _initialPos;
        private Coroutine _shakeRoutine;

        private void Awake()
        {
            Instance = this;
            _initialPos = transform.localPosition;
        }

        public void Shake(float intensity, float duration)
        {
            if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
            _shakeRoutine = StartCoroutine(DoShake(intensity, duration));
        }

        private IEnumerator DoShake(float intensity, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                Vector2 offset = Random.insideUnitCircle * intensity;
                transform.localPosition = _initialPos + new Vector3(offset.x, offset.y, 0f);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = _initialPos;
        }
    }
}
using UnityEngine;

namespace BulletHell.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip explosionClip;
        [SerializeField] private AudioClip upgradeClip;

        private void Awake()
        {
            Instance = this;
        }

        public void PlayShoot() => PlayWithRandomPitch(shootClip, 0.35f, 0.95f, 1.1f);
        public void PlayHit() => PlayWithRandomPitch(hitClip, 0.4f, 0.9f, 1.15f);
        public void PlayExplosion() => PlayWithRandomPitch(explosionClip, 0.7f, 0.85f, 1.05f);
        public void PlayUpgrade() => PlayWithRandomPitch(upgradeClip, 0.8f, 1.0f, 1.0f);

        private void PlayWithRandomPitch(AudioClip clip, float volume, float minPitch, float maxPitch)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.pitch = Random.Range(minPitch, maxPitch);
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
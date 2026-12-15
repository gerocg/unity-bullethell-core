using UnityEngine;
using BulletHell.Combat;

namespace BulletHell.Data
{
    public enum PhaseRewardType
    {
        MinorUpgrade, // Post-Miniboss (Fases 1, 2, 4, 5, 7, 8)
        ShipEvolution // Post-Boss Grande (Fases 3, 6, 9)
    }

    [CreateAssetMenu(fileName = "Phase_01", menuName = "BulletHell/Wave Config")]
    public class WaveConfigSO : ScriptableObject
    {
        [Header("Phase Info")]
        public string phaseName = "Fase 1";
        public PhaseRewardType rewardType = PhaseRewardType.MinorUpgrade;

        [Header("Regular Enemies")]
        public EnemyController enemyPrefab;
        public int enemyCount = 8;
        public float spawnInterval = 0.8f;

        [Header("Boss / Mini-Boss")]
        public EnemyController bossPrefab;
    }
}
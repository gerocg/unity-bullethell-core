using UnityEngine;

namespace BulletHell.Data
{
    public enum MinorUpgradeStat
    {
        MaxHealthAndHeal,
        MoveSpeed,
        FireRate,
        BulletDamage
    }

    [CreateAssetMenu(fileName = "NewUpgrade", menuName = "BulletHell/Minor Upgrade")]
    public class UpgradeSO : ScriptableObject
    {
        public string title = "Cadencia +15%";
        [TextArea] public string description = "Aumenta la velocidad de disparo.";
        public MinorUpgradeStat statType;
        public float value = 0.15f;
    }
}
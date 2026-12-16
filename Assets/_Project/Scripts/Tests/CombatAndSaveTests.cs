using NUnit.Framework;
using UnityEngine;
using BulletHell.Combat;
using BulletHell.Persistence;

namespace BulletHell.Tests
{
    public class CombatAndSaveTests
    {
        [TearDown]
        public void Cleanup()
        {
            SaveSystem.ResetSave();
        }

        [Test]
        public void Health_TakeDamage_ReducesCurrentHealthAndTriggersDiedAtZero()
        {
            var go = new GameObject("TestEntity");
            var health = go.AddComponent<Health>();
            health.SetMaxHealth(10);

            bool diedTriggered = false;
            health.OnDied += () => diedTriggered = true;

            health.TakeDamage(4);
            Assert.AreEqual(6, health.CurrentHealth);
            Assert.IsFalse(diedTriggered);

            health.TakeDamage(10);
            Assert.AreEqual(0, health.CurrentHealth);
            Assert.IsTrue(diedTriggered);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void Health_ResetHealth_RestoresMaxHealth()
        {
            var go = new GameObject("PooledEnemy");
            var health = go.AddComponent<Health>();
            health.SetMaxHealth(20);

            health.TakeDamage(15);
            health.ResetHealth();

            Assert.AreEqual(20, health.CurrentHealth);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SaveSystem_TrySaveRecord_PersistsOnlyHigherScores()
        {
            SaveSystem.ResetSave();

            bool firstSave = SaveSystem.TrySaveRecord(500, 3);
            Assert.IsTrue(firstSave);

            bool lowerSave = SaveSystem.TrySaveRecord(250, 2);
            Assert.IsFalse(lowerSave);

            GameSaveData loaded = SaveSystem.Load();
            Assert.AreEqual(500, loaded.highScore);
            Assert.AreEqual(3, loaded.highestPhase);
        }
    }
}
using System;
using System.IO;
using UnityEngine;

namespace BulletHell.Persistence
{
    [Serializable]
    public class GameSaveData
    {
        public int highScore;
        public int highestPhase;
    }

    public static class SaveSystem
    {
        private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "bullethell_save.json");

        public static GameSaveData Load()
        {
            if (!File.Exists(SavePath))
            {
                return new GameSaveData { highScore = 0, highestPhase = 1 };
            }

            try
            {
                string json = File.ReadAllText(SavePath);
                GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
                return data ?? new GameSaveData { highScore = 0, highestPhase = 1 };
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Error leyendo save, usando valores por defecto: {ex.Message}");
                return new GameSaveData { highScore = 0, highestPhase = 1 };
            }
        }

        public static bool TrySaveRecord(int score, int phase)
        {
            GameSaveData current = Load();
            bool isNewRecord = false;

            if (score > current.highScore)
            {
                current.highScore = score;
                isNewRecord = true;
            }

            if (phase > current.highestPhase)
            {
                current.highestPhase = phase;
            }

            try
            {
                string json = JsonUtility.ToJson(current, prettyPrint: true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] No se pudo guardar el progreso: {ex.Message}");
            }

            return isNewRecord;
        }

        public static void ResetSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using BulletHell.Combat;
using BulletHell.Core;
using BulletHell.Data;
using BulletHell.Player;
using BulletHell.Persistence;

namespace BulletHell.UI
{
    public class GameUIManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private PlayerController player;
        [SerializeField] private Health playerHealth;

        [Header("HUD")]
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI phaseText;

        [Header("Upgrade Panel")]
        [SerializeField] private GameObject upgradePanel;
        [SerializeField] private List<UpgradeSO> minorUpgradePool;
        [SerializeField] private Button[] optionButtons; // 3 botones
        [SerializeField] private TextMeshProUGUI[] optionTitles;
        [SerializeField] private TextMeshProUGUI[] optionDescriptions;

        [Header("Game Over Panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI finalScoreText;

        [Header("Records (JSON)")]
        [SerializeField] private TextMeshProUGUI highScoreText;

        private int _currentPhase = 1;
        private GameSaveData _saveData;

        private int _currentScore = 0;

        private void OnEnable()
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
            playerHealth.OnDied += HandlePlayerDied;
            waveManager.OnScoreAdded += AddScore;
            waveManager.OnPhaseStarted += UpdatePhaseUI;
            waveManager.OnPhaseCompletedWithReward += OpenUpgradeSelection;
        }

        private void OnDisable()
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
            playerHealth.OnDied -= HandlePlayerDied;
            waveManager.OnScoreAdded -= AddScore;
            waveManager.OnPhaseStarted -= UpdatePhaseUI;
            waveManager.OnPhaseCompletedWithReward -= OpenUpgradeSelection;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            upgradePanel.SetActive(false);
            gameOverPanel.SetActive(false);
            UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
            AddScore(0);
            _saveData = SaveSystem.Load();
            if (highScoreText != null)
            {
                highScoreText.text = $"BEST: {_saveData.highScore}";
            }
        }

        private void UpdateHealthUI(int current, int max)
        {
            healthText.text = $"HP: {current}/{max}";
        }

        private void AddScore(int points)
        {
            _currentScore += points;
            scoreText.text = $"SCORE: {_currentScore}";
        }

        private void UpdatePhaseUI(int phaseNumber, string phaseName)
        {
            _currentPhase = phaseNumber;
            phaseText.text = $"FASE {phaseNumber}: {phaseName}";
        }

        private void OpenUpgradeSelection(PhaseRewardType rewardType)
        {
            Time.timeScale = 0f; // Pausa el juego mientras elegís
            upgradePanel.SetActive(true);

            // Limpiar listeners anteriores de los 3 botones
            for (int i = 0; i < optionButtons.Length; i++)
            {
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].gameObject.SetActive(false);
            }

            if (rewardType == PhaseRewardType.ShipEvolution)
            {
                // Recompensa de Boss Grande: Evolución estructural de la nave
                optionButtons[0].gameObject.SetActive(true);
                optionTitles[0].text = $"EVOLUCIÓN DE NAVE (NV. {player.ShipEvolutionLevel + 1})";
                optionDescriptions[0].text = "Desbloquea un nuevo sistema de cañones láser.";
                optionButtons[0].onClick.AddListener(() =>
                {
                    player.EvolveShip();
                    CloseUpgradePanel();
                });
            }
            else
            {
                // Recompensa de Miniboss: 3 mejoras menores al azar
                List<UpgradeSO> poolCopy = new List<UpgradeSO>(minorUpgradePool);
                int count = Mathf.Min(optionButtons.Length, poolCopy.Count);

                for (int i = 0; i < count; i++)
                {
                    int randomIndex = Random.Range(0, poolCopy.Count);
                    UpgradeSO chosen = poolCopy[randomIndex];
                    poolCopy.RemoveAt(randomIndex);

                    optionButtons[i].gameObject.SetActive(true);
                    optionTitles[i].text = chosen.title;
                    optionDescriptions[i].text = chosen.description;

                    optionButtons[i].onClick.AddListener(() =>
                    {
                        player.ApplyMinorUpgrade(chosen);
                        CloseUpgradePanel();
                    });
                }
            }
        }

        private void CloseUpgradePanel()
        {
            upgradePanel.SetActive(false);
            Time.timeScale = 1f;
            waveManager.NotifyUpgradeSelected();
        }

        
        private void HandlePlayerDied()
        {
            Time.timeScale = 0f;
            player.gameObject.SetActive(false);

            bool isNewRecord = SaveSystem.TrySaveRecord(_currentScore, _currentPhase);
            _saveData = SaveSystem.Load();

            gameOverPanel.SetActive(true);
            string recordTag = isNewRecord ? "\n¡NUEVO RÉCORD!" : "";
            finalScoreText.text = $"PUNTUACIÓN FINAL: {_currentScore}\nRÉCORD: {_saveData.highScore} (FASE MÁX: {_saveData.highestPhase}){recordTag}";
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
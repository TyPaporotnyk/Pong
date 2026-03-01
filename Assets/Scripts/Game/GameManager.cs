using System;
using Core.Sound;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    [RequireComponent(typeof(SoundManager))]
    public class GameManager : MonoBehaviour
    {
        [SerializeField] Goal.Goal goalFirst;
        [SerializeField] Goal.Goal goalSecond;
        [SerializeField] KeyCode startGameKey = KeyCode.Space;
        [SerializeField] KeyCode exitMainMenuKey = KeyCode.Escape;

        private SoundManager _soundManager;
        private bool _isGameStarted;
        private int _firstPlayerScore;
        private int _secondPlayerScore;

        public int FirstPlayerScore => _firstPlayerScore;
        public int SecondPlayerScore => _secondPlayerScore;

#region Actions
        public event Action OnGameStarted;
        public event Action OnGameStopped;
        // public event Action OnGameOver;
        public event Action OnScoreChanged;
#endregion

        private Action _onGoalFirst;
        private Action _onGoalSecond;

        private void OnEnable()
        {
            _onGoalFirst = () => AddScore(ref _secondPlayerScore);
            _onGoalSecond = () => AddScore(ref _firstPlayerScore);
        
            goalFirst.OnGoal += _onGoalFirst;
            goalSecond.OnGoal += _onGoalSecond;
        }
        
        void OnDisable()
        {
            goalFirst.OnGoal -= _onGoalFirst;
            goalSecond.OnGoal -= _onGoalSecond;
        }

        void Awake()
        {
            _soundManager = GetComponent<SoundManager>();
        }

        void Start()
        {
            StopGame();
        }

        private void Update()
        {
            CheckStartGame();
            CheckExitMainMenu();
        }

        private void AddScore(ref int score)
        {
            score++;
            PlayStopGameSound();
            StopGame();
            OnScoreChanged?.Invoke();
        }

        private void StopGame()
        {
            Time.timeScale = 0;
            _isGameStarted = false;
            OnGameStopped?.Invoke();
        }

        private void StartGame()
        {
            Time.timeScale = 1;
            _isGameStarted = true;
            OnGameStarted?.Invoke();
        }
        
        private void CheckStartGame()
        {
            if (_isGameStarted) return;
            if (Input.GetKeyDown(startGameKey)) StartGame();
        }

        private void CheckExitMainMenu()
        {
            if (Input.GetKeyDown(exitMainMenuKey)) ExitMainMenu();
        }

        private void ExitMainMenu()
        {
            SceneManager.LoadScene("MainMenuScene");
        }
        
        private void PlayStopGameSound()
        {
            _soundManager.PlaySound(SoundType.Stop);
        }
    }
}
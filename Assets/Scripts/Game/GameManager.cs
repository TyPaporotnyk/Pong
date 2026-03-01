using System;
using Core.Sound;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    [RequireComponent(typeof(SoundManager))]
    public class GameManager : NetworkBehaviour
    {
        [SerializeField] Goal.Goal goalFirst;
        [SerializeField] Goal.Goal goalSecond;
        [SerializeField] KeyCode startGameKey = KeyCode.Space;
        [SerializeField] KeyCode exitMainMenuKey = KeyCode.Escape;

        private SoundManager _soundManager;
        private bool _isGameStarted;

        // SyncVar автоматически синхронизирует счёт с клиентом
        [SyncVar(hook = nameof(OnScoreChangedHook))]
        private int _firstPlayerScore;
        [SyncVar(hook = nameof(OnScoreChangedHook))]
        private int _secondPlayerScore;

        public int FirstPlayerScore => _firstPlayerScore;
        public int SecondPlayerScore => _secondPlayerScore;

        #region Actions
        public event Action OnGameStarted;
        public event Action OnGameStopped;
        public event Action OnScoreChanged;
        #endregion

        private Action _onGoalFirst;
        private Action _onGoalSecond;

        private void OnEnable()
        {
            // Голы считает только сервер
            if (!isServer) return;
            
            _onGoalFirst = () => AddScore(ref _secondPlayerScore);
            _onGoalSecond = () => AddScore(ref _firstPlayerScore);
        
            goalFirst.OnGoal += _onGoalFirst;
            goalSecond.OnGoal += _onGoalSecond;
        }
        
        void OnDisable()
        {
            if (!isServer) return;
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
            RpcOnScoreChanged(); // сообщаем всем клиентам
        }

        [ClientRpc]
        private void RpcOnScoreChanged()
        {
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
            if (Input.GetKeyDown(exitMainMenuKey))
            {
                if (NetworkServer.active && NetworkClient.isConnected)
                    NetworkManager.singleton.StopHost();
                else
                    NetworkManager.singleton.StopClient();
            }
        }
        
        private void PlayStopGameSound()
        {
            _soundManager.PlaySound(SoundType.Stop);
        }

        private void OnScoreChangedHook(int oldVal, int newVal)
        {
            OnScoreChanged?.Invoke();
        }
    }
}
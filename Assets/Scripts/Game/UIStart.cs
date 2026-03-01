using UnityEngine;
using TMPro;
namespace Game
{
    public class UIStart : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        
        private TextMeshProUGUI _scoreText;
        
        void OnEnable()
        {
            gameManager.OnGameStarted += OnGameStarted;
            gameManager.OnGameStopped += OnGameStopped;
            Debug.Log(gameManager);
        }

        void OnDisable()
        {
            gameManager.OnGameStarted -= OnGameStarted;
            gameManager.OnGameStopped -= OnGameStopped;
        }

        void Awake()
        {
            _scoreText = GetComponent<TextMeshProUGUI>();
            
        }

        void OnGameStarted()
        {
            _scoreText.enabled = false;
        }

        void OnGameStopped()
        {
            _scoreText.enabled = true;
        }
    }
}
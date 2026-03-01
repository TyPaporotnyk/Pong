using TMPro;
using UnityEngine;

namespace Game
{
    public class UIScore : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;
        
        [SerializeField] TextMeshProUGUI scoreFisrtText;
        [SerializeField] TextMeshProUGUI scoreSecondText;

        void OnEnable()
        {
            gameManager.OnScoreChanged += UpdateText;
            UpdateText();
        }

        void OnDisable()
        {
            gameManager.OnScoreChanged -= UpdateText;
        }

        void UpdateText()
        {
            scoreFisrtText.text = $"{gameManager.FirstPlayerScore}";
            scoreSecondText.text = $"{gameManager.SecondPlayerScore}";
        }
    }
}
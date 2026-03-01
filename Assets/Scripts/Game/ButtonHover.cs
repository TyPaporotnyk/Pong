using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    [RequireComponent(typeof(Button))]
    public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float sizeIncrease = 1.2f;

        private TextMeshProUGUI _text;
        private float _size;

        void Awake()
        {
            _text = GetComponentInChildren<TextMeshProUGUI>();
        }
        
        void Start()
        {
            _size = _text.fontSize;
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            _text.fontSize = _size * sizeIncrease;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _text.fontSize = _size;
        }
    }
}
using Core;
using Core.Sound;
using Game;
using UnityEngine;

namespace Ball
{
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(SoundManager))]
    public class Ball : MonoBehaviour
    {
        [SerializeField] float startSpeed = 5f;
        [SerializeField] float speedIncrease = 0.5f;
        [SerializeField] float maxSpeed = 15f;
        [SerializeField] Vector2 startPosition = Vector2.zero;  
        [SerializeField] LayerMask wallLayer;
        [SerializeField] GameManager gameManager;
        
        private float _speed;
        private Rigidbody2D _rb;
        private SoundManager _soundManager;
        private Vector2 _moveDirection;
        
        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _soundManager =  GetComponent<SoundManager>();
        }
    
        void OnEnable()
        {
            gameManager.OnGameStarted += Reset;
            gameManager.OnGameStopped += Reset;
        }

        void OnDisable()
        {
            gameManager.OnGameStarted -= Reset;
            gameManager.OnGameStopped -= Reset;
        }

        void Start()
        {
            Reset();
        }
    
        void FixedUpdate()
        {
            Move();
        }
        
        public void Reset()
        {
            _speed = startSpeed;
            _moveDirection = GetStartMoveDirection();
            transform.position = startPosition;
        }

        void Move()
        {
            Vector2 targetVelocity = _moveDirection * _speed;
            _rb.MovePosition(_rb.position + targetVelocity * Time.fixedDeltaTime);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (((1 << collision.gameObject.layer) & wallLayer.value) != 0)
            {
                ContactPoint2D contact = collision.contacts[0];
                
                MirrorMoveDirection(contact.normal);
                IncreaseSpeed();
                PlaySound();
            }
        }
    
        Vector2 GetStartMoveDirection()
        {
            return Random.insideUnitCircle.normalized;
        }

        void MirrorMoveDirection(Vector2 normal)
        {
            _moveDirection = Vector2.Reflect(_moveDirection, normal);
        }

        void IncreaseSpeed()
        {
            _speed += speedIncrease;
            _speed = Mathf.Clamp(_speed, 0, maxSpeed);
        }

        void PlaySound()
        {
            _soundManager.PlaySound(SoundType.Bounce);
        }
    }
}

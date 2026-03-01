using Core;
using Core.Sound;
using Game;
using Mirror;
using UnityEngine;

namespace Ball
{
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(SoundManager))]
    public class Ball : NetworkBehaviour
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
            if (!isServer) return;
            gameManager.OnGameStarted += Reset;
            gameManager.OnGameStopped += Reset;
        }

        void OnDisable()
        {
            if (!isServer) return;
            gameManager.OnGameStarted -= Reset;
            gameManager.OnGameStopped -= Reset;
        }

        void Start()
        {
            if (!isServer) return;
            Reset();
        }
    
        void FixedUpdate()
        {
            if (!isServer) return;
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
            if (!isServer) return;
            if (((1 << collision.gameObject.layer) & wallLayer.value) != 0)
            {
                ContactPoint2D contact = collision.contacts[0];
                
                MirrorMoveDirection(contact.normal);
                IncreaseSpeed();
                RpcPlaySound();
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

        [ClientRpc]
        void RpcPlaySound()
        {
            _soundManager.PlaySound(SoundType.Bounce);
        }
    }
}

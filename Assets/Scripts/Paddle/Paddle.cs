using Game;
using Mirror;
using UnityEngine;

namespace Paddle
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class Paddle : NetworkBehaviour
    {
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] KeyCode upKey = KeyCode.W;
        [SerializeField] KeyCode downKey = KeyCode.S;
        [SerializeField] Vector3 startPosition;
        [SerializeField] GameManager gameManager;
        [SerializeField] Transform topWall;
        [SerializeField] Transform bottomWall;
        [SerializeField] int playerIndex = 0; // 0 для хоста, 1 для клиента

        private Rigidbody2D _rb;
        private Vector2 _moveDirection;
        private float _moveLimitationTop;
        private float _moveLimitationBottom;
        private bool _isMyPaddle = false;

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

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        void Start()
        {
            float paddleHalfHeight = GetComponent<BoxCollider2D>().bounds.extents.y;
            float wallHalfHeight = topWall.GetComponent<BoxCollider2D>().bounds.extents.y;

            _moveLimitationTop = topWall.position.y - wallHalfHeight - paddleHalfHeight;
            _moveLimitationBottom = bottomWall.position.y + wallHalfHeight + paddleHalfHeight;
        }

        public override void OnStartClient()
        {
            int myIndex = NetworkServer.active ? 0 : 1;
            _isMyPaddle = (myIndex == playerIndex);
        }

        void Update()
        {
            if (!_isMyPaddle) return;
            CheckInput();
        }

        void FixedUpdate()
        {
            if (!_isMyPaddle) return;
            Move();
        }

        void Move()
        {
            Vector2 targetVelocity = _moveDirection * moveSpeed;
            Vector2 move = _rb.position + targetVelocity * Time.fixedDeltaTime;

            if (move.y < _moveLimitationBottom || move.y > _moveLimitationTop) return;

            _rb.MovePosition(move);
        }

        void CheckInput()
        {
            if (Input.GetKey(upKey)) _moveDirection = Vector2.up;
            else if (Input.GetKey(downKey)) _moveDirection = Vector2.down;
            else _moveDirection = Vector2.zero;
        }

        void Reset()
        {
            transform.position = startPosition;
        }
    }
}
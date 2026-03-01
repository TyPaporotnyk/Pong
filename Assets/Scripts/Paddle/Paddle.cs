using Game;
using UnityEngine;


namespace Paddle
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class Paddle : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] KeyCode upKey = KeyCode.W;
        [SerializeField] KeyCode downKey = KeyCode.S;
        [SerializeField] Vector3 startPosition;
        [SerializeField] GameManager gameManager;
        
        private Rigidbody2D _rb;
        private Vector2 _moveDirection;
        
        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        void OnEnable()
        {
            gameManager.OnGameStarted += Reset;
            gameManager.OnGameStopped += Reset;
        }

        // void OnDisable()
        // {
        //     gameManager.OnGameStarted -= Reset;
        //     gameManager.OnGameStopped -= Reset;
        // }
        
        void Update()
        {
            CheckInput();
        }
        
        void FixedUpdate()
        {
            Move();
        }
        
        void Move()
        {
            Vector2 targetVelocity = _moveDirection * moveSpeed;
            _rb.MovePosition(_rb.position + targetVelocity * Time.fixedDeltaTime);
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

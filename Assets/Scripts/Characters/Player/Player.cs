using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Characters
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class Player : MonoBehaviour
    {
        [Header("Params")]
        [Range(10, 100)] public float raycastDistance = 20;
        public Rigidbody2D rb;
        public Animator animator;
        [Header("State")]
        [SerializeField] private StatePreview statePreview;
        private IPlayerState currentState;
        public PlayerStateIdle stateIdle = new();
        public PlayerStateMoving stateMoving = new();
        [Header("Movement")]
        public bool canMove = true;
        public Vector2 speedMax = new(10, 2);
        public float speedMultiplier = 1;
        public float acceleration = 5;
        public Vector3 moveDirection;
        public Vector2 currentSpeed;
        [Header("Jumping")]
        public bool canJump = false;
        public bool isAbleToJump;
        [Space()]
        public float jumpPower = 10;
        public float energyRecoverySeconds = 1;
        [Range(1, 2)] public float jumpLowMultiplier = 1.5f;
        [Range(0, 1)] public float jumpCoyoteSeconds = 0.1f;
        [Range(0, 1)] public float jumpBufferingSeconds = 0.2f;
        [Header("Ground Check")]
        public bool isGrounded;
        [SerializeField] public LayerMask groundLayers;
        public Vector2 boxCastSize = new(2, 1);
        [SerializeField] private float distance = 0.6f;
        [SerializeField] private float velocityMaxY = 50;
        [SerializeField, Range(1, 2)] private float fallMultiplier = 1.1f;
        [Header("Input")]
        public InputActionReference moveInput;
        public InputActionReference jumpInput;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            SwitchState(stateIdle);
        }

        private void Update()
        {
            if (groundLayers.value > 0)
            {
                isGrounded = Physics2D.BoxCast(transform.position, boxCastSize, transform.rotation.z, -transform.up, distance, groundLayers);
            }

            animator.SetBool("isGrounded", isGrounded);
            animator.SetFloat("speed", Mathf.Abs(currentSpeed.x));
            animator.SetFloat("linearVelocityY", rb.linearVelocityY);

            currentState.Update(this);
        }

        private void FixedUpdate()
        {
            Vector2 targetSpeed = speedMax * speedMultiplier;
            rb.linearVelocityX = Mathf.Clamp(currentSpeed.x, -targetSpeed.x, targetSpeed.x);

            if (rb.linearVelocityY > 0)
            {
                if (!isAbleToJump && rb.linearVelocityY / jumpPower < 0.6f)
                {
                    rb.linearVelocityY += Physics2D.gravity.y * (jumpLowMultiplier - 1);
                }
            }
            else if (rb.linearVelocityY < 0)
            {
                rb.linearVelocityY += Physics2D.gravity.y * (fallMultiplier - 1);
            }
        }

        public void SwitchState(IPlayerState to)
        {
            currentState = to;
            currentState.Enter(this);

            switch (to)
            {
                case PlayerStateMoving:
                    statePreview = StatePreview.Moving;
                    break;
                default:
                    statePreview = StatePreview.Idle;
                    break;
            }
        }

        public void Move(Vector2 direction)
        {
            float x = direction.x == 0 ? 0 : direction.x / Mathf.Abs(direction.x);
            float y = direction.y == 0 ? 0 : direction.y / Mathf.Abs(direction.y);
            moveDirection.Set(x, y, 0);

            float scaleX = moveDirection.x == 0 ? transform.localScale.x : moveDirection.x;
            transform.localScale = new(scaleX, transform.localScale.y, transform.localScale.z);
        }

        void OnDrawGizmos()
        {
            if (groundLayers.value > 0)
            {
                Gizmos.color = isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireCube(new Vector2(transform.position.x, transform.position.y - distance), boxCastSize);
                Gizmos.color = Color.red;
            }

            currentState?.OnDrawGizmos(this);
        }

        public enum StatePreview
        {
            Idle, Moving
        }
    }
}

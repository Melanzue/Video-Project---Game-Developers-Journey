using System;
using UnityEngine;

namespace Project.Characters
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
    public class Enemy : MonoBehaviour
    {
        [Header("Params")]
        [Range(10, 100)] public float raycastDistance = 20;
        private Rigidbody2D rb;
        private Animator animator;
        [Header("State")]
        [SerializeField] private StatePreview statePreview;
        private IEnemyState currentState;
        public EnemyStateIdle stateIdle = new();
        public EnemyStateCombat stateCombat = new();
        [Header("Move")]
        public bool canMove = true;
        [SerializeField] private Vector2 speedMax = new(10, 2);
        public float speedMaxMultiplier = 1;
        [SerializeField] private float acceleration = 5;
        private Vector3 moveDirection;
        public Vector2 currentSpeed;
        [Header("Special Abilities")]
        public bool canUseAbility;
        public bool canJump = false;
        [SerializeField] private bool canFly = false;
        [Space()]
        [SerializeField] private float abilityPower = 10;
        [SerializeField] private float energyRecoverySeconds = 1;
        [SerializeField, Range(1, 2)] private float jumpLowMultiplier = 1.5f;
        [SerializeField, Range(0, 1)] private float jumpCoyoteSeconds = 0.1f;
        [SerializeField, Range(0, 1)] private float abilityBufferingSeconds = 0.2f;
        [SerializeField] private float climbRaycastDistance = 1;
        private bool hasEnergy;
        private float recoverySecondsElapsed;
        private float abilityBufferingSecondsLeft;
        private float jumpCoyoteSecondsLeft;
        [Header("Ground Check")]
        [SerializeField] public LayerMask groundLayers;
        public Vector2 boxCastSize = new(2, 1);
        [SerializeField] private float distance = 0.6f;
        [SerializeField] private float velocityMaxY = 50;
        [SerializeField, Range(1, 2)] private float fallMultiplier = 1.1f;
        public bool isGrounded;


        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
        }

        private void Start()
        {
            SwitchState(stateIdle);
        }

        private void Update()
        {
            if (canMove)
            {
                if (!canJump)
                {
                    Vector2 targetSpeed = new(speedMax.x * speedMaxMultiplier, 0);
                    currentSpeed.x = Mathf.Lerp(currentSpeed.x, moveDirection.x * targetSpeed.x, acceleration * Time.deltaTime);
                    animator.SetFloat("Speed", Mathf.Abs(currentSpeed.x));
                }
                else if (canJump && !isGrounded)
                {
                    Vector2 targetSpeed = new(speedMax.x * speedMaxMultiplier, 0);
                    currentSpeed.x = Mathf.Lerp(currentSpeed.x, moveDirection.x * targetSpeed.x, acceleration * Time.deltaTime);
                }
                else
                {
                    currentSpeed.x = 0;
                    animator.SetFloat("Speed", Mathf.Abs(currentSpeed.x));
                }
            }

            if (groundLayers.value > 0)
            {
                isGrounded = Physics2D.BoxCast(transform.position, boxCastSize, transform.rotation.z, -transform.up, distance, groundLayers);
                animator.SetBool("isGrounded", isGrounded);
            }

            if (hasEnergy)
            {
                abilityBufferingSecondsLeft = canUseAbility && (canJump || canFly) ? abilityBufferingSeconds : abilityBufferingSecondsLeft;
                jumpCoyoteSecondsLeft = isGrounded || canFly ? jumpCoyoteSeconds : jumpCoyoteSecondsLeft;

                abilityBufferingSecondsLeft = Mathf.Clamp(abilityBufferingSecondsLeft - Time.deltaTime, 0, abilityBufferingSeconds);
                jumpCoyoteSecondsLeft = Mathf.Clamp(jumpCoyoteSecondsLeft - Time.deltaTime, 0, jumpCoyoteSeconds);

                if (abilityBufferingSecondsLeft > 0 && jumpCoyoteSecondsLeft > 0)
                {
                    abilityBufferingSecondsLeft = jumpCoyoteSecondsLeft = 0;
                    rb.linearVelocityY = abilityPower;
                    hasEnergy = false;
                    animator.SetTrigger("Ability");
                }
            }
            else
            {
                if (recoverySecondsElapsed < energyRecoverySeconds) recoverySecondsElapsed += Time.deltaTime;
                else
                {
                    recoverySecondsElapsed = 0;
                    hasEnergy = true;
                }
            }

            currentState.Update(this);
        }

        private void FixedUpdate()
        {
            Vector2 targetSpeed = speedMax * speedMaxMultiplier;
            rb.linearVelocityX = Mathf.Clamp(currentSpeed.x, -targetSpeed.x, targetSpeed.x);

            if (canJump)
            {
                if (!canUseAbility && rb.linearVelocityY > 0)
                {
                    rb.linearVelocityY += Physics2D.gravity.y * (jumpLowMultiplier - 1);
                }
            }

            if (rb.linearVelocityY < 0)
            {
                rb.linearVelocityY += Physics2D.gravity.y * (fallMultiplier - 1);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            currentState.OnCollisionEnter(this, collision);
        }

        public void Move(Vector2 direction)
        {
            float x = direction.x == 0 ? 0 : direction.x / Mathf.Abs(direction.x);
            float y = direction.y == 0 ? 0 : direction.y / Mathf.Abs(direction.y);
            moveDirection.Set(x, y, 0);

            float scaleX = moveDirection.x == 0 ? transform.localScale.x : moveDirection.x;
            transform.localScale = new(scaleX, transform.localScale.y, transform.localScale.z);
        }

        public void SwitchState(IEnemyState to)
        {
            currentState = to;
            currentState.Enter(this);

            switch (to)
            {
                case EnemyStateCombat:
                    statePreview = StatePreview.Combat;
                    break;
                default:
                    statePreview = StatePreview.Idle;
                    break;
            }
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
            Idle, Combat
        }
    }
}
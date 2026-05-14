using UnityEngine;

namespace Project.Characters
{
    public class PlayerStateMoving : IPlayerState
    {
        private bool hasEnergy;
        private float recoverySecondsElapsed;
        private float jumpBufferingSecondsLeft;
        private float jumpCoyoteSecondsLeft;

        public void Enter(Player player)
        {

        }

        public void Update(Player player)
        {
            if (hasEnergy)
            {
                jumpBufferingSecondsLeft = player.isAbleToJump && player.canJump ? player.jumpBufferingSeconds : jumpBufferingSecondsLeft;
                jumpCoyoteSecondsLeft = player.isGrounded ? player.jumpCoyoteSeconds : jumpCoyoteSecondsLeft;

                jumpBufferingSecondsLeft = Mathf.Clamp(jumpBufferingSecondsLeft - Time.deltaTime, 0, player.jumpBufferingSeconds);
                jumpCoyoteSecondsLeft = Mathf.Clamp(jumpCoyoteSecondsLeft - Time.deltaTime, 0, player.jumpCoyoteSeconds);

                if (jumpBufferingSecondsLeft > 0 && jumpCoyoteSecondsLeft > 0)
                {
                    jumpBufferingSecondsLeft = jumpCoyoteSecondsLeft = 0;
                    player.rb.linearVelocityY = player.jumpPower;
                    hasEnergy = false;
                    player.animator.SetTrigger("jump");
                }
            }
            else
            {
                if (recoverySecondsElapsed < player.energyRecoverySeconds) recoverySecondsElapsed += Time.deltaTime;
                else
                {
                    recoverySecondsElapsed = 0;
                    hasEnergy = true;
                }
            }

            Vector2 targetSpeed = new(player.speedMax.x * player.speedMultiplier, 0);
            player.currentSpeed.x = Mathf.Lerp(player.currentSpeed.x, player.moveDirection.x * targetSpeed.x * player.speedMultiplier, player.acceleration * Time.deltaTime);

            player.Move(player.moveInput.action.ReadValue<Vector2>());
            if (player.canJump) player.isAbleToJump = player.jumpInput.action.IsInProgress();
        }

        public void OnCollisionEnter(Player player, Collision2D collision)
        {

        }

        public void OnDrawGizmos(Player player)
        {

        }
    }
}

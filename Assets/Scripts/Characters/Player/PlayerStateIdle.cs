using UnityEngine;

namespace Project.Characters
{
    public class PlayerStateIdle : IPlayerState
    {
        public void Enter(Player player)
        {
            player.currentSpeed.x = 0;
            player.animator.SetFloat("speed", Mathf.Abs(player.currentSpeed.x));
        }

        public void Update(Player player)
        {
            if (player.canMove && (player.moveInput.action.IsPressed() || player.jumpInput.action.IsPressed()))
            {
                player.SwitchState(player.stateMoving);
            }
        }

        public void OnCollisionEnter(Player player, Collision2D collision)
        {

        }

        public void OnDrawGizmos(Player player)
        {

        }
    }
}

using UnityEngine;

namespace Project.Characters
{
    public class EnemyStateIdle : IEnemyState
    {
        private float raycastGroundDistance = 5;
        private RaycastHit2D playerHit, groundHit, wallHit;
        private Vector3 direction;

        public void Enter(Enemy enemy)
        {
            enemy.speedMaxMultiplier = 0.5f;
            direction = enemy.transform.right;
        }

        public void Update(Enemy enemy)
        {
            if (enemy.isGrounded)
            {
                wallHit = Physics2D.Raycast(enemy.transform.position, direction, enemy.boxCastSize.x / 2 + 0.5f);
                groundHit = Physics2D.Raycast(enemy.transform.position, direction - enemy.transform.up, raycastGroundDistance, enemy.groundLayers);
                if (!groundHit || wallHit) direction *= -1;
            }

            if (enemy.canJump)
            {
                enemy.canUseAbility = true;
            }

            enemy.Move(direction);

            playerHit = Physics2D.Raycast(enemy.transform.position, direction, enemy.raycastDistance);
            if (!playerHit || !playerHit.collider.CompareTag("Player")) return;
            enemy.stateCombat.playerLastSeenPosition = playerHit.point;
            enemy.SwitchState(enemy.stateCombat);
        }

        public void OnCollisionEnter(Enemy enemy, Collision2D collision)
        {

        }

        public void OnDrawGizmos(Enemy enemy)
        {
            Gizmos.color = playerHit && playerHit.collider.CompareTag("Player") ? Color.green : Color.red;
            Gizmos.DrawRay(enemy.transform.position, direction * enemy.raycastDistance);
            Gizmos.color = Color.red;

            Gizmos.color = wallHit ? Color.green : Color.red;
            Gizmos.DrawRay(enemy.transform.position, new Vector3(direction.x * enemy.boxCastSize.x / 2 + 0.5f, 0));
            Gizmos.color = Color.red;

            Gizmos.color = groundHit ? Color.green : Color.red;
            Gizmos.DrawRay(enemy.transform.position, (direction - enemy.transform.up) * raycastGroundDistance);
            Gizmos.color = Color.red;
        }
    }
}
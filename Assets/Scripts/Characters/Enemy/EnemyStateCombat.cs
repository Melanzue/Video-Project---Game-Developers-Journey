using UnityEngine;

namespace Project.Characters
{
    public class EnemyStateCombat : IEnemyState
    {
        public Vector3 playerLastSeenPosition;
        private float searchSeconds = 5;
        private float searchSecondsElapsed;
        private Vector2 direction;
        private RaycastHit2D hit;

        public void Enter(Enemy enemy)
        {
            enemy.speedMaxMultiplier = 1f;
        }

        public void Update(Enemy enemy)
        {
            bool isAtLastSeenPosition = Mathf.Abs(enemy.transform.position.x - playerLastSeenPosition.x) < 0.5f;
            if (isAtLastSeenPosition)
            {
                enemy.Move(Vector2.zero);

                if (searchSecondsElapsed < searchSeconds)
                {
                    searchSecondsElapsed += Time.deltaTime;
                    return;
                }

                enemy.SwitchState(enemy.stateIdle);
            }

            hit = Physics2D.Raycast(enemy.transform.position, direction, enemy.raycastDistance * 1.5f);

            if (hit && hit.collider.CompareTag("Player"))
            {
                Player player = hit.collider.GetComponent<Player>();
                searchSecondsElapsed = 0;
                playerLastSeenPosition = player.transform.position;
            }

            direction = Vector3.Normalize(playerLastSeenPosition - enemy.transform.position);
            enemy.Move(direction);
            enemy.canUseAbility = enemy.canJump ? true : direction.y > 0;
        }

        public void OnCollisionEnter(Enemy enemy, Collision2D collision)
        {

        }

        public void OnDrawGizmos(Enemy enemy)
        {
            Gizmos.color = hit && hit.collider.CompareTag(enemy.tag) ? Color.green : Color.red;
            Gizmos.DrawRay(enemy.transform.position, direction * enemy.raycastDistance * 1.5f);
            Gizmos.color = Color.red;
        }
    }
}

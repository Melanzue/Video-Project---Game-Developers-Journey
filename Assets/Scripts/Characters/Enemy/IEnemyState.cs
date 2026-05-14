using UnityEngine;

namespace Project.Characters
{
    public interface IEnemyState
    {
        void Enter(Enemy enemy);
        void Update(Enemy enemy);
        void OnCollisionEnter(Enemy enemy, Collision2D collision);
        void OnDrawGizmos(Enemy enemy);
    }
}

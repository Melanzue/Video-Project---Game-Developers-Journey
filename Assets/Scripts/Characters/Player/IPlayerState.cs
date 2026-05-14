using UnityEngine;

namespace Project.Characters
{
    public interface IPlayerState
    {
        void Enter(Player player);
        void Update(Player player);
        void OnCollisionEnter(Player player, Collision2D collision);
        void OnDrawGizmos(Player player);
    }
}

using UnityEngine;
using UnityEngine.Events;

namespace Project
{
    public class OnCollision : MonoBehaviour
    {
        [SerializeField] private UnityEvent OnCollisionEnter;

        void OnCollisionEnter2D(Collision2D collision)
        {
            OnCollisionEnter.Invoke();
        }
    }
}

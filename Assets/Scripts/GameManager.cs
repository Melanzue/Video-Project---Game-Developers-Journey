using UnityEngine;
using UnityEngine.Events;

namespace Project
{
    public class GameManager : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent OnStart;

        void Start()
        {
            OnStart.Invoke();
        }

        public void Exit()
        {
            Application.Quit();
        }
    }
}

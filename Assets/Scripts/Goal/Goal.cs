using System;
using UnityEngine;

namespace Goal
{
    public class Goal: MonoBehaviour
    {
        [SerializeField] LayerMask ballLayer;

        public event Action OnGoal;
        
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (((1 << collision.gameObject.layer) & ballLayer.value) != 0)
            {
                OnGoal?.Invoke();
            }
        }
    }
}
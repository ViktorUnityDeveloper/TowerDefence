using System;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Presentation.View
{
    [RequireComponent(typeof(Collider))]
    public class EnemyView : MonoBehaviour, IEnemyView
    {
        [SerializeField] private Collider _collider;
        
        public Collider Collider => _collider;
        public Vector3 Position => transform.position;
        
        public event Action<EnemyView> OnEnemyDied;
        public event Action<int> OnDamageChanged;
        
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }

        public void TakeDamage(int damage)
        {
            OnDamageChanged?.Invoke(damage);
        }

        public void OnEnemyDiedInvoke()
        {
            OnEnemyDied?.Invoke(this);
        }
    }
}
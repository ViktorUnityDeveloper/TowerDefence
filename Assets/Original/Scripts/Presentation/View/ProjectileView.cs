using System;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Presentation.View
{
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public class ProjectileView : MonoBehaviour, IProjectileView
    {
        private Collider _collider;
        private Rigidbody _rigidbody;
        public Transform Transform => transform;
        
        public event Action<IDamageable> OnHitDamageable;

        private void Awake()
        {
            _collider = GetComponent<SphereCollider>();
            _collider.isTrigger = true;
            
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.isKinematic = true;
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            IDamageable damageable = other.GetComponent<IDamageable>();
            
            if (damageable != null)
            {
                OnHitDamageable?.Invoke(damageable);
            }
        }
       
        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}
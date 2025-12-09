using System;
using UnityEngine;

namespace Original.Scripts.Presentation.View
{
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public class TowerView : MonoBehaviour
    {
        [SerializeField] private Transform _firePosition;
        private float _radius;

        private SphereCollider _collider;
        private Rigidbody _rigidbody;
        
        public Transform FirePosition => _firePosition;
        
        public event Action<EnemyView> OnEnemyEnter;
        public event Action<EnemyView> OnEnemyExit;

        private void Awake()
        {
            _collider = GetComponent<SphereCollider>();
            _collider.isTrigger = true;
   
            
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.isKinematic = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            EnemyView enemy = other.GetComponent<EnemyView>();
            if (enemy != null)
            {
                OnEnemyEnter?.Invoke(enemy);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            EnemyView enemy = other.GetComponent<EnemyView>();
            if (enemy != null)
            {
                OnEnemyExit?.Invoke(enemy);
            }
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, _radius);
        }

        public void Init(float radius)
        {
            _radius = radius;
            _collider.radius = _radius;
        }
    }
}
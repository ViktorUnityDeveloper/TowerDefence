
using System;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Domain.Entity.Projectiles
{
    public abstract class BaseProjectile : IPooledObject
    {
        protected const float LifeTime = 10f;
        
        protected readonly IProjectileView _view;
        
        protected int _damage;
        protected float _speed;
        protected float _currentLifeTime;
        public int Damage => _damage;

        public bool IsActive { get; private set; }
        
        public event Action<IPooledObject> OnReturnToPoolEvent;

        protected BaseProjectile(IProjectileView view)
        {
            _view = view;
            _view.OnHitDamageable += OnHit;
        }

        public virtual void Update()
        {
            UpdateLifeTime();
        }

        public virtual void Reset()
        {
            _currentLifeTime = LifeTime;
            IsActive = true;
            _view.SetActive(true);
        }

        public virtual void OnDespawn()
        {
            IsActive = false;
            _view.SetActive(false);
            OnReturnToPoolEvent?.Invoke(this);
        }

        public void SetDamage(int damage)
        {
            _damage = damage;
        }

        public void SetSpeed(float speed)
        {
            _speed = speed;
        }
        
        public void SetPosition(Vector3 position)
        {
            _view.Transform.position = position;
        }

        public void SetRotation(Quaternion rotation)
        {
            _view.Transform.rotation = rotation;
        }
        
        protected virtual void UpdateLifeTime()
        {
            _currentLifeTime -= Time.deltaTime;
        
            if (_currentLifeTime <= 0)
            {
                OnDespawn();
            }
        }
        
        protected abstract void Move();
        
        protected abstract void OnHit(IDamageable damageable);

        protected abstract void TakeDamage(IDamageable damageable);
    }
}
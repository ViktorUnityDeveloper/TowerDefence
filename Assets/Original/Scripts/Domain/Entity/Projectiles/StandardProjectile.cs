using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Domain.Entity
{
    public class StandardProjectile : BaseProjectile
    {
        public StandardProjectile(IProjectileView view) : base(view)
        {
        }

        public override void Update()
        {
            base.Update();
            Move();
        }
        
        protected override void Move()
        {
            _view.Transform.Translate(Vector3.forward * _speed * Time.deltaTime);
        }

        protected override void OnHit(IDamageable damageable)
        {
            TakeDamage(damageable);
        }
        

        protected override void TakeDamage(IDamageable damageable)
        {
            damageable.TakeDamage(Damage);
            OnDespawn();
        }
    }
}
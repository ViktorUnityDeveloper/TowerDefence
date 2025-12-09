using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Domain.Entity.Projectiles
{
    public class ExplosiveProjectile : BaseProjectile
    {
        private const float ArcHeight = 10f;
        
        private Vector3 _startPos;
        private Vector3 _targetPos;
        
        private float _duration;
        private float _elapsedTime;
        private bool _isFlying;
        private float _explosionRadius;

        public ExplosiveProjectile(IProjectileView view)
            : base(view)
        {
        }

        public void SetExplosionRadius(float radius)
        {
            _explosionRadius = radius;
        }
        public void Launch(Vector3 startPos, Vector3 targetPos)
        {
            _startPos = startPos;
            _targetPos = targetPos;
            _elapsedTime = 0f;
            _isFlying = true;
            
            float distance = Vector3.Distance(_startPos, _targetPos);
            _duration = distance / _speed;

            SetPosition(_startPos);
            SetRotation(Quaternion.LookRotation(_targetPos - _startPos));
            _view.SetActive(true);
        }

        public override void Update()
        {
            base.Update();
            if (_isFlying)
            {
                Move();
                    
                float distanceToTarget = Vector3.Distance(_view.Transform.position, _targetPos);
                
                if (distanceToTarget <= 0.1f) 
                {
                    Explode();
                }
            };
        }
        
        public override void OnDespawn()
        {
            _isFlying = false;
            base.OnDespawn();
        }

        protected override void Move()
        {
            _elapsedTime += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(_elapsedTime / _duration);

            Vector3 pos = Vector3.Lerp(_startPos, _targetPos, normalizedTime);
            pos.y += Mathf.Sin(normalizedTime * Mathf.PI) * ArcHeight;
            SetPosition(pos);

            Vector3 direction = pos - _view.Transform.position;
                
            if (direction != Vector3.zero)
            {
                SetRotation(Quaternion.LookRotation(direction));
            }
        }
            
        protected override void OnHit(IDamageable damageable)
        {
            Explode();
        }

        protected override void TakeDamage(IDamageable damageable)
        {
            damageable.TakeDamage(Damage);
        }
        
        private void Explode()
        {
            _isFlying = false;
            
            Collider[] hits = Physics.OverlapSphere(_view.Transform.position, _explosionRadius);
            foreach (var hit in hits)
            {
                IDamageable damageable = hit.GetComponent<IDamageable>();
                
                if (damageable != null)
                {
                    TakeDamage(damageable);
                };
            }
            
            OnDespawn();
        }
    }
}
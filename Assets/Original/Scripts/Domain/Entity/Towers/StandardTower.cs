using UnityEngine;

namespace Original.Scripts.Domain.Entity
{
    public class StandardTower
    {
        public int Damage { get; private set; }
        public float AttackSpeed { get; private set; }
        
        public float ProjectileSpeed { get; private set; }
        
        public float RotateSpeed { get; private set; }
        public int Price { get; private set; }

        private float _attackCooldown;

        public StandardTower(int damage, float attackSpeed, float projectileSpeed, float rotateSpeed,  int price)
        {
            Damage = damage;
            AttackSpeed = attackSpeed;
            ProjectileSpeed = projectileSpeed;
            RotateSpeed = rotateSpeed;
            Price = price;

            ResetCooldown();
        }

        public bool CanAttack()
        {
            bool isFire = false;
            
            _attackCooldown -= Time.deltaTime;
            
            if (_attackCooldown <= 0f)
            {
                _attackCooldown = AttackSpeed;
                isFire = true;
            }
            
            return isFire;
        }

        public void ResetCooldown()
        {
            _attackCooldown = 0f;
        }
    }
}
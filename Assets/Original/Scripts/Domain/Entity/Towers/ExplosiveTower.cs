namespace Original.Scripts.Domain.Entity
{
    public class ExplosiveTower : StandardTower
    {
        public float ExplosionRadius {get; private set;}
        
        public ExplosiveTower(int damage, float attackSpeed, float projectileSpeed, float rotateSpeed, int price, float explosionRadius) 
            : base(damage, attackSpeed, projectileSpeed, rotateSpeed, price)
        {
            ExplosionRadius = explosionRadius;
        }
    }
}
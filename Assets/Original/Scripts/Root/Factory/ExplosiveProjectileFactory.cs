using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Root.Factory
{
    public class ExplosiveProjectileFactory : StandardProjectileFactory
    {
        private readonly ProjectileView _projectilePrefab;
        private readonly ProjectileUpdater _projectileUpdater;

        public ExplosiveProjectileFactory(ProjectileView projectilePrefab, ProjectileUpdater projectileUpdater)
            : base(projectilePrefab, projectileUpdater)
        {
            _projectilePrefab = projectilePrefab;
            _projectileUpdater = projectileUpdater;
        }
        
        public override BaseProjectile Create(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            ProjectileView projectileView = GameObject.Instantiate(_projectilePrefab, position,
                rotation, parent);
            
            ExplosiveProjectile explosiveProjectile = new ExplosiveProjectile(projectileView);
            
            _projectileUpdater.Registration(explosiveProjectile);
            
            return explosiveProjectile;
        }
    }
}
using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Root.Factory
{
    public class StandardProjectileFactory : IFactory<BaseProjectile>
    {
        protected const float Speed = 50;
        
        private readonly ProjectileView _projectilePrefab;
        private readonly ProjectileUpdater _projectileUpdater;

        public StandardProjectileFactory(ProjectileView projectilePrefab, ProjectileUpdater projectileUpdater)
        {
            _projectilePrefab = projectilePrefab;
            _projectileUpdater = projectileUpdater;
        }
        
        public virtual BaseProjectile Create(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            ProjectileView projectileView = GameObject.Instantiate(_projectilePrefab, position,
                rotation, parent);
            
            StandardProjectile standardProjectile = new StandardProjectile(projectileView);
            
            _projectileUpdater.Registration(standardProjectile);
            
            return standardProjectile;
        }
    }
}
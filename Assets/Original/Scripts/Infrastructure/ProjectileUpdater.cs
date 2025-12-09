using System.Collections.Generic;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Entity.Projectiles;

namespace Original.Scripts.Infrastructure
{
    public class ProjectileUpdater
    {
        private List<BaseProjectile> _projectiles = new List<BaseProjectile>();
        
        public void Registration(BaseProjectile baseProjectile)
        {
            _projectiles.Add(baseProjectile);
        }

        public void Update()
        {
            for (int i = 0; i < _projectiles.Count; i++)
            {
                if(_projectiles[i].IsActive)
                {
                    _projectiles[i].Update(); 
                }
            }
        }
    }
}
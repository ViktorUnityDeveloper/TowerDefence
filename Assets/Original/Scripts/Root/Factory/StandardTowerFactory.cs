using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.ConfigSO;
using Original.Scripts.Presentation.Controllers;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Root.Factory
{
    public class StandardTowerFactory : IFactory<ITowerController>
    {
        protected readonly IPoolObject<BaseProjectile> _projectilePool;
        protected readonly TowerUpdater _towerUpdater;
        protected readonly TowerConfig _towerConfig;
        public StandardTowerFactory(IPoolObject<BaseProjectile> projectilePool,
            TowerUpdater towerUpdater, TowerConfig towerConfig)
        {
            _projectilePool = projectilePool;
            _towerUpdater = towerUpdater;
            _towerConfig = towerConfig;
        }

        public virtual ITowerController Create(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            TowerView towerView = GameObject.Instantiate(_towerConfig.Prefab, position,
                rotation, parent);
            towerView.Init(_towerConfig.AttackRadius);
            
            StandardTower standardTower = new StandardTower(_towerConfig.Damage,
                _towerConfig.AttackSpeed,_towerConfig.ProjectileSpeed,  _towerConfig.RotateSpeed, _towerConfig.Price);
            
            TowerController towerController = new TowerController(standardTower, towerView, _projectilePool);
            _towerUpdater.Registration(towerController);
            
            return towerController;
        }
    }
}
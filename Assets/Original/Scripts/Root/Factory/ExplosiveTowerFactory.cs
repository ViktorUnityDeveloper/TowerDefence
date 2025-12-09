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
    public class ExplosiveTowerFactory : StandardTowerFactory
    {
        public ExplosiveTowerFactory(IPoolObject<BaseProjectile> projectilePool,
            TowerUpdater towerUpdater, TowerConfig towerConfig) : base(projectilePool, towerUpdater, towerConfig)
        {
        }

        public override ITowerController Create(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            TowerView towerView = GameObject.Instantiate(_towerConfig.Prefab, position,
                rotation, parent);
            towerView.Init(_towerConfig.AttackRadius);
            
            ExplosiveTower standardTower = new ExplosiveTower
            (_towerConfig.Damage,  _towerConfig.AttackSpeed, _towerConfig.ProjectileSpeed,
                    _towerConfig.RotateSpeed, _towerConfig.Price, _towerConfig.ExplosiveRadius);
            
            ExplosiveTowerController towerController = new ExplosiveTowerController
                (standardTower, towerView, _projectilePool);
            
            _towerUpdater.Registration(towerController);
            
            return towerController;
        }
    }
}
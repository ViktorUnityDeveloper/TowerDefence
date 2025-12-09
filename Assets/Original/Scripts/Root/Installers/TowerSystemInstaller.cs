using System.Collections.Generic;
using Original.Scripts.Application.Gameplay;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.ConfigSO;
using Original.Scripts.Presentation.View;
using Original.Scripts.Root.Factory;
using UnityEngine;

namespace Original.Scripts.Root.Installers
{
    public class TowerSystemInstaller : MonoBehaviour
    {
        [SerializeField] private List<SlotView> _towerSlots;
        [SerializeField] private ProjectileView _standardProjectilePrefab;
        [SerializeField] private ProjectileView _explosiveProjectilePrefab;
        [SerializeField] private TowerConfig _standardTowerConfig;
        [SerializeField] private TowerConfig _explosiveTowerConfig;
        [SerializeField] private Transform _poolProjectileParent;
        
        private TowerShop _towerShop;
        private TowerUpdater _towerUpdater;
        private ProjectileUpdater _projectileUpdater;
        private TowerBuilder _towerBuilder;
        
        private IFactory<ITowerController> _standardTowerFactory;
        private IFactory<ITowerController> _explosiveTowerFactory;
        
        public TowerShop TowerShop => _towerShop;
        public TowerUpdater TowerUpdater => _towerUpdater;
        public ProjectileUpdater ProjectileUpdater => _projectileUpdater;
        
        public void Init(Wallet wallet)
        {
            _towerUpdater = new TowerUpdater();
            _projectileUpdater = new ProjectileUpdater();
            
            CreateTowerFactories();
            
            List<ISlot> slots = _towerSlots.ConvertAll(x => (ISlot)x);
            
            _towerBuilder = new TowerBuilder(slots, _standardTowerFactory, _explosiveTowerFactory);
            _towerShop = new TowerShop(_towerBuilder, wallet);
        }
        
        private void CreateTowerFactories()
        {

            StandardProjectileFactory standardProjectileFactory = new StandardProjectileFactory(_standardProjectilePrefab,
                _projectileUpdater);
            
            ObjectPool<BaseProjectile> standardProjectilePool = new ObjectPool<BaseProjectile>(standardProjectileFactory, _poolProjectileParent);
            
            _standardTowerFactory = new StandardTowerFactory(standardProjectilePool, _towerUpdater, 
                _standardTowerConfig);
            
          
            ExplosiveProjectileFactory explosiveProjectileFactory = new ExplosiveProjectileFactory(_explosiveProjectilePrefab, 
                _projectileUpdater);
            
            ObjectPool<BaseProjectile> explosiveProjectilePool = new ObjectPool<BaseProjectile>(explosiveProjectileFactory, _poolProjectileParent);
            
            _explosiveTowerFactory = new ExplosiveTowerFactory(explosiveProjectilePool, _towerUpdater,
                _explosiveTowerConfig);
        }
        
        public void UpdateSystem()
        {
            _towerUpdater.Update();
            _projectileUpdater.Update();
        }
        
        public void Dispose()
        {
            _towerUpdater.Dispose();
        }
    }
}
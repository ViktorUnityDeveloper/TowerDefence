using System.Collections.Generic;
using Original.Scripts.Application.Handlers;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.Controllers;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Root.Factory
{
    public class EnemyFactory : IFactory<IEnemyController>
    {
        private readonly EnemyView _viewPrefab;
        private readonly List<Transform> _waypoints;
        private readonly EnemiesUpdater _updater;
        private readonly RewardKilledEnemyHandler _rewardKilledEnemyHandler;
        private readonly CompletePathEnemyHandler _completePathEnemyHandler;
        public EnemyFactory(EnemyView viewPrefab, List<Transform> waypoints, EnemiesUpdater updater,
            RewardKilledEnemyHandler rewardKilledEnemyHandler, CompletePathEnemyHandler completePathEnemyHandler)
        {
            _viewPrefab = viewPrefab;
            _waypoints = waypoints;
            _updater = updater;
            _rewardKilledEnemyHandler = rewardKilledEnemyHandler;
            _completePathEnemyHandler = completePathEnemyHandler;
        }
        public IEnemyController Create(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            Enemy enemy = new Enemy(100, 3, 10, 10);
            
            EnemyView enemyView = GameObject.Instantiate(_viewPrefab, position,
                rotation, parent);
            
            EnemyController enemyController = new EnemyController(_waypoints, enemyView, enemy,
                _rewardKilledEnemyHandler, _completePathEnemyHandler);
            
            _updater.Registration(enemyController);
            
            return enemyController ;
        }
    }
}
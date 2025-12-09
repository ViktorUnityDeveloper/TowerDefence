using System.Collections.Generic;
using Original.Scripts.Application.Gameplay;
using Original.Scripts.Application.Handlers;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.View;
using Original.Scripts.Root.Factory;
using UnityEngine;

namespace Original.Scripts.Root.Installers
{
    public class EnemySystemInstaller : MonoBehaviour
    {
        [SerializeField] private Transform _enemySpawnPoint;
        [SerializeField] private List<Transform> _enemyWaypoints;
        [SerializeField] private List<Wave> _waves;
        [SerializeField] private EnemyView _enemyPrefab;
        [SerializeField] private Transform _poolParent;
        
        private EnemyWaveSpawner _waveSpawner;
        private EnemiesUpdater _enemiesUpdater;
        private EnemyWaveHandler _waveHandler;
        private IFactory<IEnemyController> _enemyFactory;
        private IPoolObject<IEnemyController> _enemyPool;
        
        public EnemyWaveSpawner WaveSpawner => _waveSpawner;
        public EnemiesUpdater EnemiesUpdater => _enemiesUpdater;
        
        public void Init(
            GameResultHandler gameResultHandler,
            RewardKilledEnemyHandler rewardHandler,
            CompletePathEnemyHandler completePathHandler)
        {
            _enemiesUpdater = new EnemiesUpdater();
            
            _enemyFactory = new EnemyFactory(
                _enemyPrefab, 
                _enemyWaypoints, 
                _enemiesUpdater,
                rewardHandler, 
                completePathHandler
            );
            
            _enemyPool = new ObjectPool<IEnemyController>(_enemyFactory, _poolParent);
            _waveSpawner = new EnemyWaveSpawner(_waves, _enemyPool, _enemySpawnPoint);
            _waveHandler = new EnemyWaveHandler(_waveSpawner);
            
            _waveHandler.OnAllWaveCompletedEvent += gameResultHandler.OnWin;
        }
        
        public void StartWave()
        {
            _waveSpawner?.StartWave();
        }
        
        public void UpdateSystem()
        {
            _waveSpawner?.Update();
            _enemiesUpdater?.Update();
        }
        
        public void Dispose()
        {
            _enemiesUpdater?.Dispose();
            _waveHandler?.Dispose();
        }
    }
}
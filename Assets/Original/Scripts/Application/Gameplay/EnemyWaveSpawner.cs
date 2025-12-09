using System;
using System.Collections.Generic;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Application.Gameplay
{
    public class EnemyWaveSpawner
    {
        private readonly List<Wave> _waves;
        
        private readonly IPoolObject<IEnemyController> _pool;
        
        private readonly Transform _spawnPoint;
    
        private int _currentWaveIndex = 0;
        private int _spawnedCount = 0;
        
        private float _spawnTimer = 0f;
        private float _currentDelay = 0f;
        
        private bool _isWaveActive = false;
        public bool IsLastWave => CheckLastWave(); 
        public bool IsAllEnemiesWaveSpawned {get; private set;}
        public int EnemiesToSpawn => _waves[_currentWaveIndex].Count;
        
        public event Action<IEnemyController> OnSpawnEnemyEvent;
    
        public EnemyWaveSpawner(List<Wave> waves, IPoolObject<IEnemyController> pool, Transform spawnPoint)
        {
            _waves = waves;
            _pool = pool;
            _spawnPoint = spawnPoint;
            
            SetWave(0);
        }
    
        public void StartWave()
        {
            _isWaveActive = true;
            _spawnTimer = 0f;
            _spawnedCount = 0;
            IsAllEnemiesWaveSpawned = false;
            _currentDelay = _waves[_currentWaveIndex].GetRandomDelay();
        }
    
        public void Update()
        {
            if (!_isWaveActive || IsAllEnemiesWaveSpawned) return;
    
            _spawnTimer += Time.deltaTime;
    
            if (_spawnedCount < _waves[_currentWaveIndex].Count && _spawnTimer >= _currentDelay)
            {
                _spawnTimer = 0f;
                _spawnedCount++;
                
                SpawnEnemy();

                _currentDelay = _waves[_currentWaveIndex].GetRandomDelay();
    
                if (_spawnedCount >= _waves[_currentWaveIndex].Count)
                {
                    IsAllEnemiesWaveSpawned = true;
                    _isWaveActive = false;
                }
            }
        }
        
        public void NextWave()
        {
            if (_currentWaveIndex + 1 < _waves.Count)
            {
                _currentWaveIndex++;
                SetWave(_currentWaveIndex);
                StartWave();
            }
        }
        
        private bool CheckLastWave()
        {
            bool isLastWave = false;

            if (_currentWaveIndex == _waves.Count - 1)
            {
                isLastWave = true;
            };
            
            return isLastWave;
        }
    
        private void SetWave(int index)
        {
            _spawnedCount = 0;
            _spawnTimer = 0f;
            IsAllEnemiesWaveSpawned = false;
        }
        
        private void SpawnEnemy()
        {
            IEnemyController enemy = _pool.Get();
            enemy.Reset();
            OnSpawnEnemyEvent?.Invoke(enemy);
        }
    }
    
    [Serializable]
    public class Wave
    {
        public int Count;
    
        [Range(0.1f, 5f)]
        public float MinDelay;
    
        [Range(0.1f, 5f)]
        public float MaxDelay;

        public float GetRandomDelay()
        {
            float random = UnityEngine.Random.Range(MinDelay, MaxDelay);
            return random;
        }
    }
}
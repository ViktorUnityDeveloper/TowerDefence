using System;
using System.Collections.Generic;
using Original.Scripts.Application.Gameplay;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Application.Handlers
{
    public class EnemyWaveHandler
    {
        private EnemyWaveSpawner _spawner;
        private int _deadEnemies;
        
        private readonly List<IEnemyController> _activeEnemies = new List<IEnemyController>();
        
        public event Action OnWaveCompletedEvent;
        public event Action OnAllWaveCompletedEvent;
        public EnemyWaveHandler(EnemyWaveSpawner spawner)
        {
            _spawner = spawner;
            _spawner.OnSpawnEnemyEvent += HandleEnemySpawned;

            OnWaveCompletedEvent += _spawner.NextWave;
        }

        private void HandleEnemySpawned(IEnemyController enemy)
        {
            if (_activeEnemies.Contains(enemy) == false)
            {
                _activeEnemies.Add(enemy);
                enemy.OnDiedEvent += HandleEnemyDied;
            }
        }
        
        private void HandleEnemyDied(IEnemyController enemy)
        {
            _deadEnemies++;
            enemy.OnDiedEvent -= HandleEnemyDied;
            _activeEnemies.Remove(enemy);
            Debug.Log($"Врагов убито {_deadEnemies} из {_spawner.EnemiesToSpawn}");

            if (_deadEnemies == _spawner.EnemiesToSpawn)
            {
                if (_spawner.IsLastWave == false)
                {
                    OnWaveCompletedEvent?.Invoke();
                    Debug.Log("Волна закончена");
                    _deadEnemies = 0;
                }
                else
                {
                    OnAllWaveCompletedEvent?.Invoke();
                    Debug.Log("Волны пройдены");
                }
                
  
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _activeEnemies.Count; i++)
            {
                if (_activeEnemies[i] != null)
                {
                    _activeEnemies[i].OnDiedEvent -= HandleEnemyDied;
                }
            }
    
            _activeEnemies.Clear();
            
            OnWaveCompletedEvent -= _spawner.NextWave;
        }
    }
}
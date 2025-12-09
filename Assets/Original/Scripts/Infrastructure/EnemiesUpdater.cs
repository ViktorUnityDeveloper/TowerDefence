using System.Collections.Generic;
using Original.Scripts.Domain.Interfaces;

namespace Original.Scripts.Infrastructure
{
    public class EnemiesUpdater
    {
        private List<IEnemyController> _enemies = new List<IEnemyController>();
        
        public void Registration(IEnemyController enemyController)
        {
            _enemies.Add(enemyController);
        }

        public void Update()
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].IsActive)
                {
                    _enemies[i].Update(); 
                }
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i] != null)
                {
                    _enemies[i].Dispose(); 
                }
            }
        }
    }
}
using System.Collections.Generic;
using Original.Scripts.Domain.Interfaces;

namespace Original.Scripts.Infrastructure
{
    public class TowerUpdater
    {
        private List<ITowerController> _towers = new List<ITowerController>();
        
        public void Registration(ITowerController TowerController)
        {
            _towers.Add(TowerController);
        }

        public void Update()
        {
            for (int i = 0; i < _towers.Count; i++)
            {
                _towers[i].Update(); 
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _towers.Count; i++)
            {
                _towers[i].Dispose(); 
            }
        }
    }
}
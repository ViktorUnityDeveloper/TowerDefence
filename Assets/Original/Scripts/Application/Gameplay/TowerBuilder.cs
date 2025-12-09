using System.Collections.Generic;
using Original.Scripts.Domain;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Application.Gameplay
{
    public class TowerBuilder
    {
        private readonly List<ISlot> _slots;
        private readonly IFactory<ITowerController> _standardTowerFactory;
        private readonly IFactory<ITowerController> _explosiveTowerFactory;

        public TowerBuilder(List<ISlot> slots, IFactory<ITowerController> standardTowerFactory,
            IFactory<ITowerController> explosiveTowerFactory)
        {
            _slots = slots;
            _standardTowerFactory = standardTowerFactory;
            _explosiveTowerFactory = explosiveTowerFactory;
        }

        public bool TryBuild(TowerType towerType)
        {
            List<ISlot> freeSlots = GetFreeSlots();

            bool IsBuild = false;
            
            if (freeSlots.Count != 0)
            {
                System.Random random = new System.Random();
                int index = random.Next(freeSlots.Count);

                ISlot selectedSlot = freeSlots[index];
                selectedSlot.SetIsBuild(true);
                
                IFactory<ITowerController> factory = GetFactoryByType(towerType);
                ITowerController tower = factory.Create(selectedSlot.BuildPoint.position,
                    Quaternion.identity);
                
                IsBuild = true;
            }
            
            return IsBuild;
        }

        private List<ISlot> GetFreeSlots()
        {
            List<ISlot> freeSlots = new List<ISlot>();

            for (int i = 0; i < _slots.Count; i++)
            {
                ISlot slot = _slots[i];
                
                if (slot.IsBuild == false)
                {
                    freeSlots.Add(slot);
                }
            }

            return freeSlots;
        }
        
        private IFactory<ITowerController> GetFactoryByType(TowerType type)
        {
            switch (type)
            {
                case TowerType.StandardTower:
                    return _standardTowerFactory;
                case TowerType.ExplosiveTower:
                    return _explosiveTowerFactory;
                default:
                    throw new System.Exception("Unknown type: " + type);
            }
        }
    }
}
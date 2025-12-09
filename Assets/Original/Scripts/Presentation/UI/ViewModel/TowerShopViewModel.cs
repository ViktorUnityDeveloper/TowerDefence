using System;
using System.Collections.Generic;
using Original.Scripts.Application.Gameplay;
using Original.Scripts.Presentation.ConfigSO;
using UniRx;

namespace Original.Scripts.Presentation.UI.ViewModel
{
    public class TowerShopViewModel
    {
        private readonly TowerShop _towerShop;
        public ReactiveCollection<TowerConfig> Towers { get; } = new ReactiveCollection<TowerConfig>();
        
        public event Action<TowerConfig> OnTowerSelected;

        public TowerShopViewModel(TowerShop towerShop, List<TowerConfig> towers)
        {
            _towerShop = towerShop;
            for (int i = 0; i < towers.Count; i++)
            {
                Towers.Add(towers[i]);
            }
        }

        public void SelectTower(TowerConfig towerConfig)
        {
            _towerShop.TryBuyTower(towerConfig.TowerType, towerConfig.Price);
        }
    }
}
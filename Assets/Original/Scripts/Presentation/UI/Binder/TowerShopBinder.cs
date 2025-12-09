using System.Collections.Generic;
using Original.Scripts.Application.Gameplay;
using Original.Scripts.Presentation.ConfigSO;
using Original.Scripts.Presentation.UI.View;
using Original.Scripts.Presentation.UI.ViewModel;
using UnityEngine;

namespace Original.Scripts.Presentation.UI.Binder
{
    public class TowerShopBinder
    {
        private const float _spacing = 200f; 
        
        private readonly TowerShopView _view;
        private readonly TowerShopViewModel _viewModel;
        private readonly List<TowerShopItemView> _spawnedItems = new List<TowerShopItemView>();
        
        public TowerShopBinder(TowerShopView view, TowerShopViewModel viewModel)
        {
            _view = view;
            _viewModel = viewModel;

            Bind();
        }

        private void Bind()
        {
            int count = _viewModel.Towers.Count;

            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) / 2f) * _spacing;
                Vector3 pos = new Vector3(x, 0, 0);
                
                TowerShopItemView item = GameObject.Instantiate(_view.ItemPrefab, _view.ContentParent);
                item.transform.localPosition = pos;
                
                item.Init(_viewModel.Towers[i], OnItemClicked);

                _spawnedItems.Add(item);
            }
        }

        private void OnItemClicked(TowerConfig config)
        {
            _viewModel.SelectTower(config);
        }
    }
}
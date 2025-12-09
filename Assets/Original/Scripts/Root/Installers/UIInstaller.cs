using System.Collections.Generic;
using Original.Scripts.Application.Gameplay;
using Original.Scripts.Application.Handlers;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Infrastructure;
using Original.Scripts.Presentation.ConfigSO;
using Original.Scripts.Presentation.UI.Binder;
using Original.Scripts.Presentation.UI.View;
using Original.Scripts.Presentation.UI.ViewModel;
using UnityEngine;

namespace Original.Scripts.Root.Installers
{
    public class UIInstaller : MonoBehaviour
    {
        [SerializeField] private Transform _canvasRoot;
        
        [Header("Prefabs")]
        [SerializeField] private MoneyView _moneyViewPrefab;
        [SerializeField] private TowerShopView _towerShopViewPrefab;
        [SerializeField] private GameResultView _gameResultViewPrefab;
        
        [SerializeField] private List<TowerConfig> _towerShopConfigs;
        
        private MoneyViewBinder _moneyViewBinder;
        private TowerShopBinder _towerShopBinder;
        private GameResultBinder _gameResultBinder;
        
        private Wallet _wallet;
        private TowerShop _towerShop;
        private SceneLoader _sceneLoader;
        private GameResultHandler _gameResultHandler;
        
        public void Init(Wallet wallet, TowerShop towerShop, SceneLoader sceneLoader,
            GameResultHandler gameResultHandler)
        {
            _wallet = wallet;
            _towerShop = towerShop;
            _gameResultHandler = gameResultHandler;
            _sceneLoader = sceneLoader;
                
            CreateMoneyUI();
            CreateShopUI();
            CreateGameResultPanel();
        }

        private void CreateMoneyUI()
        {
            MoneyViewModel moneyViewModel = new MoneyViewModel(_wallet);

            MoneyView moneyView = Instantiate(_moneyViewPrefab, _canvasRoot.transform);
            
            _moneyViewBinder = new MoneyViewBinder(moneyView, moneyViewModel);
        }

        private void CreateShopUI()
        {
            TowerShopViewModel towerShopViewModel = new TowerShopViewModel(_towerShop, _towerShopConfigs);
            
            TowerShopView towerShopView = Instantiate(_towerShopViewPrefab, _canvasRoot.transform);
            
            _towerShopBinder = new TowerShopBinder(towerShopView, towerShopViewModel);
        }

        private void CreateGameResultPanel()
        {
            GameResultViewModel gameResultViewModel = new GameResultViewModel(_sceneLoader);
            
            GameResultView gameResultView = Instantiate(_gameResultViewPrefab, _canvasRoot.transform);
            
            _gameResultBinder = new GameResultBinder(gameResultView, gameResultViewModel, _gameResultHandler);
        }

        public void Dispose()
        {
            _moneyViewBinder.Dispose();
            _gameResultBinder.Dispose();
        }
    }
}
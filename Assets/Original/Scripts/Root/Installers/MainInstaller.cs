using UnityEngine;

namespace Original.Scripts.Root.Installers
{

    [RequireComponent(typeof(PlayerInstaller))]
    [RequireComponent(typeof(GameHandlersInstaller))]
    [RequireComponent(typeof(EnemySystemInstaller))]
    [RequireComponent(typeof(TowerSystemInstaller))]
    [RequireComponent(typeof(UIInstaller))]
    public class MainInstaller : MonoBehaviour
    {
        
        private PlayerInstaller _playerInstaller;
        private GameHandlersInstaller _gameHandlersInstaller;
        private EnemySystemInstaller _enemySystemInstaller;
        private TowerSystemInstaller _towerSystemInstaller;
        private UIInstaller _uiInstaller;
        
        private void Awake()
        {

            GetInstallers();
            
           
            _playerInstaller.Init();
            
           
            _gameHandlersInstaller.Init(
                _playerInstaller.Player, 
                _playerInstaller.Wallet
            );
            
           
            _enemySystemInstaller.Init(
                _gameHandlersInstaller.GameResultHandler,
                _gameHandlersInstaller.RewardHandler,
                _gameHandlersInstaller.CompletePathHandler
            );
            
           
            _towerSystemInstaller.Init(_playerInstaller.Wallet);
            
           
            _uiInstaller.Init(
                _playerInstaller.Wallet,
                _towerSystemInstaller.TowerShop,
                _gameHandlersInstaller.SceneLoader,
                _gameHandlersInstaller.GameResultHandler
            );
        }
        
        private void Start()
        {
            _enemySystemInstaller.StartWave();
        }
        
        private void Update()
        {
            _enemySystemInstaller.UpdateSystem();
            _towerSystemInstaller.UpdateSystem();
        }
        
        private void OnDestroy()
        {
            _enemySystemInstaller.Dispose();
            _towerSystemInstaller.Dispose();
            _gameHandlersInstaller.Dispose();
            _uiInstaller.Dispose();
        }
        
        private void GetInstallers()
        {
            _playerInstaller = GetComponent<PlayerInstaller>();
            _gameHandlersInstaller = GetComponent<GameHandlersInstaller>();
            _enemySystemInstaller = GetComponent<EnemySystemInstaller>();
            _towerSystemInstaller = GetComponent<TowerSystemInstaller>();
            _uiInstaller = GetComponent<UIInstaller>();
            
            Debug.Assert(_playerInstaller != null, "PlayerInstaller не найден!");
            Debug.Assert(_gameHandlersInstaller != null, "GameHandlersInstaller не найден!");
            Debug.Assert(_enemySystemInstaller != null, "EnemySystemInstaller не найден!");
            Debug.Assert(_towerSystemInstaller != null, "TowerSystemInstaller не найден!");
            Debug.Assert(_uiInstaller != null, "UIInstaller не найден!");
        }
    }
}
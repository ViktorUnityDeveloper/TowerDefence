using Original.Scripts.Application.Handlers;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Infrastructure;
using UnityEngine;

namespace Original.Scripts.Root.Installers
{
    public class GameHandlersInstaller : MonoBehaviour
    {
        private GameResultHandler _gameResultHandler;
        private RewardKilledEnemyHandler _rewardHandler;
        private CompletePathEnemyHandler _completePathHandler;
        private SceneLoader _sceneLoader;
        
        private Player _player;
        
        public GameResultHandler GameResultHandler => _gameResultHandler;
        public RewardKilledEnemyHandler RewardHandler => _rewardHandler;
        public CompletePathEnemyHandler CompletePathHandler => _completePathHandler;
        public SceneLoader SceneLoader => _sceneLoader;
        
        public void Init(Player player, Wallet wallet)
        {
            _gameResultHandler = new GameResultHandler();
            _rewardHandler = new RewardKilledEnemyHandler(wallet);
            _completePathHandler = new CompletePathEnemyHandler(player);
            _sceneLoader = new SceneLoader();
            
            _player = player;
            _player.OnDeathEvent += _gameResultHandler.OnLose;
        }
        
        public void Dispose()
        {
            _player.OnDeathEvent -= _gameResultHandler.OnLose;
        }
    }
}
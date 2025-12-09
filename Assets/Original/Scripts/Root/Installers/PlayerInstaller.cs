using Original.Scripts.Domain.Entity;
using UnityEngine;

namespace Original.Scripts.Root.Installers
{
    public class PlayerInstaller : MonoBehaviour
    {
        [SerializeField] private int _healthPlayer = 100;
        [SerializeField] private int _startMoney = 100;
        
        private Player _player;
        private Wallet _wallet;
        
        public Player Player => _player;
        public Wallet Wallet => _wallet;
        
        public void Init()
        {
            _player = new Player(_healthPlayer);
            _wallet = new Wallet(_startMoney);
        }
    }
}
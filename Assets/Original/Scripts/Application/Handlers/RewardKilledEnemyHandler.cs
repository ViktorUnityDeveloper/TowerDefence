using Original.Scripts.Domain.Entity;

namespace Original.Scripts.Application.Handlers
{
    public class RewardKilledEnemyHandler
    {
        private Wallet _wallet;

        public RewardKilledEnemyHandler(Wallet wallet)
        {
            _wallet = wallet;
        }

        public void AddReward(Enemy enemy)
        {
            _wallet.AddMoney(enemy.Reward);
        }
        
        
    }
}
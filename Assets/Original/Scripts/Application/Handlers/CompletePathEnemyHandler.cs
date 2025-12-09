using Original.Scripts.Domain.Entity;

namespace Original.Scripts.Application.Handlers
{
    public class CompletePathEnemyHandler
    {
        private Player _player;
        
        public CompletePathEnemyHandler(Player player)
        {
            _player = player;
        }

        public void CompletePath(Enemy enemy)
        {
            _player.TakeDamage(enemy.Damage);
        }
    }
}
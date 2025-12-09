using Original.Scripts.Domain;
using Original.Scripts.Domain.Entity;

namespace Original.Scripts.Application.Gameplay
{
    public class TowerShop
    {
        private readonly TowerBuilder _builder;
        private readonly Wallet _wallet;

        public TowerShop(TowerBuilder builder, Wallet wallet)
        {
            _builder = builder;
            _wallet = wallet;
        }

        public bool TryBuyTower(TowerType type, int price)
        {
            bool result = false;

            if (_wallet.TryRemoveMoney(price))
            {

                if (_builder.TryBuild(type))
                {
                    _wallet.RemoveMoney(price);
                    result = true;
                };
                
            }
            
            return result;

        }
    }
}
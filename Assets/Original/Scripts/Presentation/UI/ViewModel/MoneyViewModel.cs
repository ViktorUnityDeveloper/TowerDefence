using Original.Scripts.Domain.Entity;
using UniRx;

namespace Original.Scripts.Presentation.UI.ViewModel
{
    public class MoneyViewModel
    {
        private readonly Wallet _wallet;
        
        public ReactiveProperty<int> Money { get; } = new();
        
        public MoneyViewModel(Wallet wallet)
        {
            _wallet = wallet;
            _wallet.OnMoneyChangedEvent += OnChangedMoney;
            Money.Value = _wallet.Money;
        }

        private void OnChangedMoney(int newMoney)
        {
            Money.Value = newMoney;
        }
        
        public void Dispose()
        {
            _wallet.OnMoneyChangedEvent -= OnChangedMoney;
        }
    }
}
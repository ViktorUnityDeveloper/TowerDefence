using System;

namespace Original.Scripts.Domain.Interfaces
{
    public interface IDamageable
    {
        public event Action<int> OnDamageChanged;
        public void TakeDamage(int damage);
    }
}
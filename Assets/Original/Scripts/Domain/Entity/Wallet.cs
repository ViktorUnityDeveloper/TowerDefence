using System;
using UnityEngine;

namespace Original.Scripts.Domain.Entity
{
    public class Wallet
    {
        public int Money { get; private set; }
        
        public event Action<int> OnMoneyChangedEvent;
        public Wallet(int startMoney)
        {
            Money = startMoney;
        }
        
        public void AddMoney(int count)
        {
            Money += count;
            OnMoneyChangedEvent?.Invoke(Money);
            Debug.Log("Player Money: " + Money);
        }

        public bool TryRemoveMoney(int count)
        {
            bool isSuccessfully = false;

            if (Money - count >= 0)
            {
                isSuccessfully = true;
            }
            
            return isSuccessfully;
        }

        public void RemoveMoney(int count)
        {
            Money -= count;
            OnMoneyChangedEvent?.Invoke(Money);
        }
    }
}
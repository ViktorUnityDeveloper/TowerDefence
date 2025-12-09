using System;
using UnityEngine;

namespace Original.Scripts.Domain.Entity
{
    public class Player
    {
        private readonly int _startHealth;
        public int Health { get; private set; }
        
        public event Action OnDeathEvent;

        public Player(int startHealth)
        {
            _startHealth = startHealth;
            
            Health = startHealth;
        }
        
        public void TakeDamage(int damage)
        {
            Health -= damage;
            
            Debug.Log("Player health: " + Health);
            
            if (Health <= 0)
            {
                Die();
            }
        }
        
        private void Die()
        {
            OnDeathEvent?.Invoke();
        }
    }
}
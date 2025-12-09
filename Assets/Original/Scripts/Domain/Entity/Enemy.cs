using System;

namespace Original.Scripts.Domain.Entity
{
   public class Enemy
   {
      private readonly int _startHealth;
      private readonly float _speed;
      public int Health { get; private set; }
      public int Reward { get; private set; }
      
      public int Damage { get; private set; }

      public bool IsAlive { get; private set; }
      
      public float Speed => _speed;
   
      public event Action OnDeathEvent;
      public event Action OnCompletePathEvent;

      public Enemy(int startHealth, float speed, int reward, int damage)
      {
         _startHealth = startHealth;
         _speed = speed;
         Health = startHealth;
         Reward = reward;
         Damage = damage;

         IsAlive = true;
      }
      
      public void TakeDamage(int damage)
      {
         Health -= damage;

         if (Health <= 0)
         {
            Die();
         }
      }
      
      private void Die()
      {
         IsAlive = false;
         OnDeathEvent?.Invoke();
      }

      public void CompletePath()
      {
         IsAlive = false;
         OnCompletePathEvent?.Invoke();
      }

      public void Reset()
      {
         Health = _startHealth;
         IsAlive = true;
      }

      public void SetAlive(bool alive)
      {
         IsAlive = alive;
      }
   }
}

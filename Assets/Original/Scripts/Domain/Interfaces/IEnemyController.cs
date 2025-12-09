using System;

namespace Original.Scripts.Domain.Interfaces
{
    public interface IEnemyController : IPooledObject
    {   
        public bool IsActive { get; }

        public event Action<IEnemyController> OnDiedEvent;
        
        public void Update();
        
        public void Dispose();
    }
}
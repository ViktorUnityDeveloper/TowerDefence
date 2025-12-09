using System;

namespace Original.Scripts.Domain.Interfaces
{
    public interface IPooledObject
    {
        public bool IsActive {get;}
        
        public event Action<IPooledObject> OnReturnToPoolEvent;
        public void Reset();
        public void OnDespawn();
    }
}
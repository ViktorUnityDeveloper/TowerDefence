
    namespace Original.Scripts.Domain.Interfaces
    {
        public interface IPoolObject<T>
        {
            public T Get();
            
            public void ReturnToPoolEvent(IPooledObject obj);
        }
    }

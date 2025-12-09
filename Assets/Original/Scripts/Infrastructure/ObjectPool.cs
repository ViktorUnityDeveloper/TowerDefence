using System.Collections.Generic;
using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Infrastructure
{
    public class ObjectPool<T> : IPoolObject<T> where T : IPooledObject
    {
        private const int InitialSize = 100;
        
        private readonly Queue<IPooledObject> _available = new();
        private readonly IFactory<T> _factory;
        
        private readonly Transform _parent;

        public ObjectPool(IFactory<T> factory, Transform parent)
        {
            _factory = factory;
            _parent = parent;

            InitialPool();
        }

        private void InitialPool()
        {
            for (int i = 0; i < InitialSize; i++)
            {
                T obj = _factory.Create(new Vector3(0,0,0), Quaternion.identity, _parent);
                obj.OnReturnToPoolEvent += ReturnToPoolEvent;
                obj.OnDespawn();
            }
        }

        public T Get()
        {
            if (_available.Count == 0)
            {
                InitialPool();
            }

            T obj = (T)_available.Dequeue();
            obj.Reset();
            return obj;
        }

        public void ReturnToPoolEvent(IPooledObject obj)
        {
            _available.Enqueue(obj);
        }
        
    }
}
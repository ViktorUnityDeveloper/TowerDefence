using UnityEngine;

namespace Original.Scripts.Domain.Interfaces
{
    public interface IFactory<T>
    {
        T Create(Vector3 position, Quaternion rotation, Transform parent = null);
    }
}
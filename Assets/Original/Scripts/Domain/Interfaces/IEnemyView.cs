using UnityEngine;

namespace Original.Scripts.Domain.Interfaces
{
    public interface IEnemyView : IDamageable
    { 
        public Collider Collider { get; }
        public Vector3 Position { get; }
       
        public void SetPosition(Vector3 position);
       
        public void SetActive(bool active);
    }
}
using UnityEngine;

namespace Original.Scripts.Domain.Interfaces
{
    public interface ITowerController
    {
        public void Update();
        
        public void Dispose();
        
        public void SetPosition(Vector3 position);
    }
}
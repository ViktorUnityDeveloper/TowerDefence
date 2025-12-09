using UnityEngine;

namespace Original.Scripts.Domain.Interfaces
{
    public interface ISlot
    {
        public bool IsBuild { get; }
        
        public Transform BuildPoint { get; }

        public void SetIsBuild(bool isBuild);
    }
}
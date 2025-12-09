using Original.Scripts.Domain.Interfaces;
using UnityEngine;

namespace Original.Scripts.Presentation.View
{
    public class SlotView : MonoBehaviour, ISlot
    {
        [SerializeField] private Transform _turretSpawnPosition;

        public bool IsBuild { get; private set; }
        
        public Transform BuildPoint => _turretSpawnPosition;

        public void SetIsBuild(bool isBuild)
        {
            IsBuild = true;
        }
    }
}
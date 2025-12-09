using System;
using UnityEngine;

namespace Original.Scripts.Domain.Interfaces
{
    public interface IProjectileView
    {
        public Transform Transform { get; }

        public event Action<IDamageable> OnHitDamageable;
        public void SetActive(bool active);
    }
}
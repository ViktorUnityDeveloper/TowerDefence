using Original.Scripts.Domain;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Presentation.ConfigSO
{
    [CreateAssetMenu(fileName = "TowerConfig", menuName = "Configs/TowerConfig")]
    public class TowerConfig : ScriptableObject
    {
        [Header("Tower Stats")]
        public int Damage;
        public float AttackRadius;
        public float AttackSpeed;
        public float RotateSpeed;
        public float ProjectileSpeed;
        public float ExplosiveRadius;
    
        [Header("Tower Shop")]
        public TowerType TowerType;
        public int Price;
        public Sprite _icon;
    
        [Header("Tower Prefab")]
        public TowerView Prefab;
    }
}

using Original.Scripts.Application.Gameplay;
using UnityEngine;

namespace Original.Scripts.Presentation.UI.View
{
    public class TowerShopView : MonoBehaviour
    {
        [SerializeField] private Transform _contentParent;
        [SerializeField] private TowerShopItemView _itemPrefab;

        public Transform ContentParent => _contentParent;
        public TowerShopItemView ItemPrefab => _itemPrefab;
    }
}
using System;
using Original.Scripts.Presentation.ConfigSO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Original.Scripts.Presentation.UI.View
{
    public class TowerShopItemView : MonoBehaviour
    {
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private Image _iconImage;

        private TowerConfig _towerConfig;

        public void Init(TowerConfig config, Action<TowerConfig> onClick)
        {
            _towerConfig = config;
            _priceText.text = config.Price.ToString();
            
            if(_iconImage != null)
            {
                _iconImage.sprite = config._icon;
            }

            _buyButton.onClick.RemoveAllListeners();
            _buyButton.onClick.AddListener(() => onClick?.Invoke(_towerConfig));
        }
    }
}
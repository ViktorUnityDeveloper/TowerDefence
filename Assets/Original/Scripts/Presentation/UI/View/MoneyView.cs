using TMPro;
using UnityEngine;

namespace Original.Scripts.Presentation.UI.View
{
    public class MoneyView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _moneyText;
        
        public TMP_Text MoneyText => _moneyText;
        
    }
}
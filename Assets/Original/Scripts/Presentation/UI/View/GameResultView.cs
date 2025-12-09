using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Original.Scripts.Presentation.UI.View
{
    public class GameResultView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private Button _restartButton;
        
        public GameObject Panel => _panel;
        public TMP_Text ResultText => _resultText;
        public Button RestartButton => _restartButton;
    }
}
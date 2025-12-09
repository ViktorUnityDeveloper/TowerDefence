using Original.Scripts.Infrastructure;
using UniRx;

namespace Original.Scripts.Presentation.UI.ViewModel
{
    public class GameResultViewModel
    {
        private const string LoseText = "YOU LOSE!";
        private const string WinText = "YOU WIN!";
    
        private readonly SceneLoader _sceneLoader;
    
        public ReactiveProperty<string> ResultText { get; } = new();
        public ReactiveProperty<bool> IsActive { get; } = new(false);

        public GameResultViewModel(SceneLoader sceneLoader)
        {
            _sceneLoader = sceneLoader;
        }
    
        public void ShowWin()
        {
            ResultText.Value = WinText;
            IsActive.Value = true;
        }
    
        public void ShowLose()
        {
            ResultText.Value = LoseText;
            IsActive.Value = true;
        }
    
        public void Hide()
        {
            IsActive.Value = false;
        }
        
        public void Restart()
        {
            _sceneLoader.RestartScene();
        }
    }
}
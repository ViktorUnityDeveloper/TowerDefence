using Original.Scripts.Application.Handlers;
using Original.Scripts.Presentation.UI.View;
using Original.Scripts.Presentation.UI.ViewModel;
using UniRx;

namespace Original.Scripts.Presentation.UI.Binder
{
    public class GameResultBinder
    {
        private readonly GameResultView _view;
        private readonly GameResultViewModel _viewModel;
        private readonly GameResultHandler _gameResultHandler;
        
        private readonly CompositeDisposable _disposables = new();
        
        public GameResultBinder(GameResultView view, GameResultViewModel viewModel,
            GameResultHandler gameResultHandler )
        {
            _view = view;
            _viewModel = viewModel;
            _gameResultHandler = gameResultHandler;

            Bind();
        }
        
        private void Bind()
        {
            _viewModel.ResultText
                .Subscribe(text => _view.ResultText.text = text)
                .AddTo(_disposables);
            
            _viewModel.IsActive
                .Subscribe(isVisible => _view.Panel.SetActive(isVisible))
                .AddTo(_disposables);
            
            _view.RestartButton.OnClickAsObservable()
                .Subscribe(_ => _viewModel.Restart())
                .AddTo(_disposables);
            
            _gameResultHandler.OnWinEvent += OnGameWin;
            _gameResultHandler.OnLoseEvent += OnGameLose;
            
            _view.Panel.SetActive(false);
        }
        private void OnGameWin()
        {
            _viewModel.ShowWin();
        }
        
        private void OnGameLose()
        {
            _viewModel.ShowLose();
        }
        
        public void Dispose()
        {
            _gameResultHandler.OnWinEvent -= OnGameWin;
            _gameResultHandler.OnLoseEvent -= OnGameLose;
            
            _disposables.Dispose();
        }
    }
}
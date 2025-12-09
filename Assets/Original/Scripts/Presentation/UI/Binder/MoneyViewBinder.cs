using Original.Scripts.Presentation.UI.View;
using Original.Scripts.Presentation.UI.ViewModel;
using UniRx;

namespace Original.Scripts.Presentation.UI.Binder
{
    public class MoneyViewBinder
    {
        private readonly MoneyViewModel _viewModel;
        private readonly MoneyView _view;
        private readonly CompositeDisposable _disposables = new();

        public MoneyViewBinder(MoneyView view, MoneyViewModel viewModel)
        {
            _viewModel = viewModel;
            _view = view;

            Bind();
        }

        private void Bind()
        {
            _viewModel.Money
                .Subscribe(value => _view.MoneyText.text = $"{value} $")
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            _disposables.Dispose();
            _viewModel.Dispose();
        }
    }
}
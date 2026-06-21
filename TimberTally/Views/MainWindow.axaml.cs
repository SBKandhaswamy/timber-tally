using Avalonia.Controls;
using Avalonia.Input;
using WoodCalculator.ViewModels;

namespace WoodCalculator.Views;

public partial class MainWindow : Window
{
    // Track open detail window so we don't open duplicates
    private SummaryDetailWindow? _detailWindow;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(System.EventArgs e)
    {
        base.OnOpened(e);
        if (DataContext is MainViewModel vm)
            vm.StorageProvider = StorageProvider;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.F6)
        {
            e.Handled = true;
            OpenSummaryDetail();
        }
    }

    private void OpenSummaryDetail()
    {
        if (DataContext is not MainViewModel mainVm) return;

        // If already open, bring it to front and refresh its data
        if (_detailWindow != null)
        {
            _detailWindow.DataContext = new SummaryDetailViewModel(mainVm);
            _detailWindow.Activate();
            return;
        }

        var detailVm = new SummaryDetailViewModel(mainVm);
        _detailWindow = new SummaryDetailWindow(detailVm);

        _detailWindow.Closed += (_, _) => _detailWindow = null;
        _detailWindow.Show(this);
    }
}

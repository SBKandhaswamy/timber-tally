using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.VisualTree;
using WoodCalculator.ViewModels;

namespace WoodCalculator.Views;

public partial class MainView : UserControl
{
    private SummaryDetailWindow? _detailWindow;

    public MainView()
    {
        InitializeComponent();
        Focusable = true;
        AttachedToVisualTree += OnAttachedToVisualTree;
        AttachedToVisualTree += (_, _) => Focus();
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.StorageProvider = TopLevel.GetTopLevel(this)?.StorageProvider;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (DataContext is not MainViewModel vm)
            return;

        if (e.Key == Key.F6)
        {
            e.Handled = true;
            OpenSummaryDetail(vm);
            return;
        }

        if (e.Key == Key.Escape && vm.IsSummaryDetailVisible)
        {
            e.Handled = true;
            vm.CloseSummaryDetailOverlay();
        }
    }

    private void OpenSummaryDetail(MainViewModel vm)
    {
        if (Application.Current?.ApplicationLifetime is ISingleViewApplicationLifetime)
        {
            vm.StorageProvider = TopLevel.GetTopLevel(this)?.StorageProvider;
            vm.ShowSummaryDetailOverlay();
            return;
        }

        if (_detailWindow != null)
        {
            _detailWindow.DataContext = new SummaryDetailViewModel(vm);
            _detailWindow.Activate();
            return;
        }

        var detailVm = new SummaryDetailViewModel(vm, () => _detailWindow?.Close());
        _detailWindow = new SummaryDetailWindow(detailVm);
        _detailWindow.Closed += (_, _) => _detailWindow = null;
        var owner = VisualRoot as Window;
        if (owner != null)
            _detailWindow.Show(owner);
        else
            _detailWindow.Show();
    }
}

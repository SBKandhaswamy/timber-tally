using Avalonia.Controls;
using WoodCalculator.ViewModels;

namespace WoodCalculator.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(System.EventArgs e)
    {
        base.OnOpened(e);
        // Give the ViewModel a reference to this window for dialog hosting
        if (DataContext is MainViewModel vm)
            vm.OwnerWindow = this;
    }
}

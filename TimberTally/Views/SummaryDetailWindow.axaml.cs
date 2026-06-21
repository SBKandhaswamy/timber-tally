using Avalonia.Controls;
using Avalonia.Input;
using WoodCalculator.ViewModels;

namespace WoodCalculator.Views;

public partial class SummaryDetailWindow : Window
{
    public SummaryDetailWindow()
    {
        InitializeComponent();
    }

    public SummaryDetailWindow(SummaryDetailViewModel vm) : this()
    {
        DataContext = vm;

        // Wire Close button
        var closeBtn = this.FindControl<Button>("CloseButton");
        if (closeBtn != null)
            closeBtn.Click += (_, _) => Close();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }
}

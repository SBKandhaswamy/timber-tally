using ReactiveUI;
using System;
using System.Reactive.Linq;
using WoodCalculator.Models;

namespace WoodCalculator.ViewModels;

public class WoodPieceViewModel : ReactiveObject
{
    private double _width;
    private double _thickness;
    private double _length;
    private int _quantity = 1;

    public double Width
    {
        get => _width;
        set => this.RaiseAndSetIfChanged(ref _width, value);
    }

    public double Thickness
    {
        get => _thickness;
        set => this.RaiseAndSetIfChanged(ref _thickness, value);
    }

    public double Length
    {
        get => _length;
        set => this.RaiseAndSetIfChanged(ref _length, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => this.RaiseAndSetIfChanged(ref _quantity, Math.Max(1, value));
    }

    // Derived — reacts to any property change
    public double CubicFeet => (Width / 12.0) * (Thickness / 12.0) * Length * Quantity;

    // Notify CubicFeet when inputs change
    public WoodPieceViewModel()
    {
        this.WhenAnyValue(x => x.Width, x => x.Thickness, x => x.Length, x => x.Quantity)
            .Subscribe(_ => this.RaisePropertyChanged(nameof(CubicFeet)));
    }

    public WoodPiece ToModel() => new()
    {
        Width = Width,
        Thickness = Thickness,
        Length = Length,
        Quantity = Quantity
    };

    public static WoodPieceViewModel FromModel(WoodPiece m) => new()
    {
        Width = m.Width,
        Thickness = m.Thickness,
        Length = m.Length,
        Quantity = m.Quantity
    };
}

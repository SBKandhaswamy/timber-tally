using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Windows.Input;
using WoodCalculator.Models;

namespace WoodCalculator.ViewModels;

public class WoodCategoryViewModel : ReactiveObject
{
    private string _categoryName = string.Empty;
    private string _woodType = string.Empty;
    private double _pricePerCubicFeet;

    public string CategoryName
    {
        get => _categoryName;
        set => this.RaiseAndSetIfChanged(ref _categoryName, value);
    }

    public string WoodType
    {
        get => _woodType;
        set => this.RaiseAndSetIfChanged(ref _woodType, value);
    }

    public double PricePerCubicFeet
    {
        get => _pricePerCubicFeet;
        set => this.RaiseAndSetIfChanged(ref _pricePerCubicFeet, Math.Max(0, value));
    }

    public ObservableCollection<WoodPieceViewModel> Pieces { get; } = new();

    // Derived totals — recalculated when any piece or price changes
    public double TotalCubicFeet => Pieces.Sum(p => p.CubicFeet);
    public double TotalAmount => TotalCubicFeet * PricePerCubicFeet;

    public ICommand AddPieceCommand { get; }
    public ICommand RemovePieceCommand { get; }

    // Raised when data changes so the parent VM can refresh
    public event Action? DataChanged;

    public WoodCategoryViewModel()
    {
        AddPieceCommand = ReactiveCommand.Create(AddPiece);
        RemovePieceCommand = ReactiveCommand.Create<WoodPieceViewModel>(RemovePiece);

        // Watch price changes
        this.WhenAnyValue(x => x.PricePerCubicFeet)
            .Subscribe(_ => RaiseDerivedChanged());

        // Watch collection changes
        Pieces.CollectionChanged += (_, _) => SubscribeToNewPieces();

        AddPiece(); // Start with one empty row
    }

    private void AddPiece()
    {
        var vm = new WoodPieceViewModel();
        vm.PropertyChanged += (_, _) => RaiseDerivedChanged();
        Pieces.Add(vm);
        RaiseDerivedChanged();
    }

    private void RemovePiece(WoodPieceViewModel piece)
    {
        if (Pieces.Count > 1)
        {
            Pieces.Remove(piece);
            RaiseDerivedChanged();
        }
    }

    private void SubscribeToNewPieces()
    {
        // Re-subscribe all so we don't double-subscribe
        foreach (var p in Pieces)
            p.PropertyChanged -= OnPieceChanged;
        foreach (var p in Pieces)
            p.PropertyChanged += OnPieceChanged;
        RaiseDerivedChanged();
    }

    private void OnPieceChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        => RaiseDerivedChanged();

    private void RaiseDerivedChanged()
    {
        this.RaisePropertyChanged(nameof(TotalCubicFeet));
        this.RaisePropertyChanged(nameof(TotalAmount));
        DataChanged?.Invoke();
    }

    public WoodCategory ToModel() => new()
    {
        CategoryName = CategoryName,
        WoodType = WoodType,
        PricePerCubicFeet = PricePerCubicFeet,
        Pieces = Pieces.Select(p => p.ToModel()).ToList()
    };

    public static WoodCategoryViewModel FromModel(WoodCategory m)
    {
        var vm = new WoodCategoryViewModel();
        vm.CategoryName = m.CategoryName;
        vm.WoodType = m.WoodType;
        vm.PricePerCubicFeet = m.PricePerCubicFeet;
        vm.Pieces.Clear();
        foreach (var p in m.Pieces)
            vm.Pieces.Add(WoodPieceViewModel.FromModel(p));
        return vm;
    }
}

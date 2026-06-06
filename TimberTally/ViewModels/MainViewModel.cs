using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using WoodCalculator.Models;

namespace WoodCalculator.ViewModels;

public class MainViewModel : ReactiveObject
{
    private string _projectName = "New Project";
    private string? _currentFilePath;
    private double _grandTotalCubicFeet;
    private double _grandTotalAmount;
    private string _statusMessage = "Ready";

    public string ProjectName
    {
        get => _projectName;
        set => this.RaiseAndSetIfChanged(ref _projectName, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
    }

    public double GrandTotalCubicFeet
    {
        get => _grandTotalCubicFeet;
        private set => this.RaiseAndSetIfChanged(ref _grandTotalCubicFeet, value);
    }

    public double GrandTotalAmount
    {
        get => _grandTotalAmount;
        private set => this.RaiseAndSetIfChanged(ref _grandTotalAmount, value);
    }

    public ObservableCollection<WoodCategoryViewModel> Categories { get; } = new();
    public ObservableCollection<SummaryLineViewModel> SummaryLines { get; } = new();

    public ICommand AddCategoryCommand { get; }
    public ICommand RemoveCategoryCommand { get; }
    public ICommand NewProjectCommand { get; }
    public ICommand SaveProjectCommand { get; }
    public ICommand SaveAsProjectCommand { get; }
    public ICommand OpenProjectCommand { get; }

    // Window reference needed for dialogs
    public Window? OwnerWindow { get; set; }

    public MainViewModel()
    {
        AddCategoryCommand = ReactiveCommand.Create(AddCategory);
        RemoveCategoryCommand = ReactiveCommand.Create<WoodCategoryViewModel>(RemoveCategory);
        NewProjectCommand = ReactiveCommand.Create(NewProject);
        SaveProjectCommand = ReactiveCommand.CreateFromTask(SaveProject);
        SaveAsProjectCommand = ReactiveCommand.CreateFromTask(SaveAsProject);
        OpenProjectCommand = ReactiveCommand.CreateFromTask(OpenProject);

        Categories.CollectionChanged += (_, _) => RefreshSummary();
        AddCategory(); // start with one category
    }

    private void AddCategory()
    {
        var cat = new WoodCategoryViewModel
        {
            CategoryName = $"Category {Categories.Count + 1}"
        };
        cat.DataChanged += RefreshSummary;
        Categories.Add(cat);
        RefreshSummary();
    }

    private void RemoveCategory(WoodCategoryViewModel cat)
    {
        if (Categories.Count > 1)
        {
            cat.DataChanged -= RefreshSummary;
            Categories.Remove(cat);
            RefreshSummary();
        }
    }

    public void RefreshSummary()
    {
        SummaryLines.Clear();

        // Group by wood type
        var byWoodType = Categories
            .GroupBy(c => string.IsNullOrWhiteSpace(c.WoodType) ? "(Unspecified)" : c.WoodType);

        foreach (var group in byWoodType)
        {
            // Wood type header
            SummaryLines.Add(new SummaryLineViewModel
            {
                Label = $"🪵 {group.Key}",
                WoodType = group.Key,
                IsSubTotal = false,
                IsPieceRow = false
            });

            foreach (var cat in group)
            {
                var catName = string.IsNullOrWhiteSpace(cat.CategoryName)
                    ? "(Unnamed)"
                    : cat.CategoryName;

                // Category subtotal row
                SummaryLines.Add(new SummaryLineViewModel
                {
                    Label = $"  ➤ {catName}",
                    WoodType = cat.WoodType,
                    CubicFeet = cat.TotalCubicFeet,
                    PricePerCft = cat.PricePerCubicFeet,
                    Amount = cat.TotalAmount,
                    IsSubTotal = true,
                    IsPieceRow = false
                });
            }

            // Wood type total
            double wTypeCft = group.Sum(c => c.TotalCubicFeet);
            double wTypeAmt = group.Sum(c => c.TotalAmount);
            SummaryLines.Add(new SummaryLineViewModel
            {
                Label = $"  {group.Key} Total",
                CubicFeet = wTypeCft,
                Amount = wTypeAmt,
                IsSubTotal = false,
                IsPieceRow = true   // reuse style for group footer line
            });
        }

        GrandTotalCubicFeet = Categories.Sum(c => c.TotalCubicFeet);
        GrandTotalAmount = Categories.Sum(c => c.TotalAmount);
    }

    // ── Persistence ────────────────────────────────────────────

    private void NewProject()
    {
        _currentFilePath = null;
        ProjectName = "New Project";
        Categories.Clear();
        AddCategory();
        StatusMessage = "New project created.";
    }

    private async Task SaveProject()
    {
        if (_currentFilePath == null)
            await SaveAsProject();
        else
            await WriteToFile(_currentFilePath);
    }

    private async Task SaveAsProject()
    {
        if (OwnerWindow == null) return;
        var file = await OwnerWindow.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Wood Calculator Project",
            DefaultExtension = "woodcalc",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Wood Calculator Project") { Patterns = new[] { "*.woodcalc" } },
                new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } }
            },
            SuggestedFileName = ProjectName
        });

        if (file != null)
        {
            _currentFilePath = file.Path.LocalPath;
            await WriteToFile(_currentFilePath);
        }
    }

    private async Task WriteToFile(string path)
    {
        try
        {
            var project = new WoodProject
            {
                ProjectName = ProjectName,
                Categories = Categories.Select(c => c.ToModel()).ToList()
            };
            var json = JsonSerializer.Serialize(project, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(path, json);
            StatusMessage = $"Saved: {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving: {ex.Message}";
        }
    }

    private async Task OpenProject()
    {
        if (OwnerWindow == null) return;
        var files = await OwnerWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Wood Calculator Project",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Wood Calculator Project") { Patterns = new[] { "*.woodcalc", "*.json" } }
            }
        });

        if (files.Count == 0) return;
        try
        {
            var json = await File.ReadAllTextAsync(files[0].Path.LocalPath);
            var project = JsonSerializer.Deserialize<WoodProject>(json);
            if (project == null) return;

            _currentFilePath = files[0].Path.LocalPath;
            ProjectName = project.ProjectName;

            Categories.Clear();
            foreach (var cat in project.Categories)
            {
                var vm = WoodCategoryViewModel.FromModel(cat);
                vm.DataChanged += RefreshSummary;
                Categories.Add(vm);
            }

            RefreshSummary();
            StatusMessage = $"Opened: {Path.GetFileName(_currentFilePath)}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening: {ex.Message}";
        }
    }
}

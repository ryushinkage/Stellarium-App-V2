using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;
using AstroDB.Models;
using AstroDB.Services;
using Avalonia.Threading;
using ReactiveUI;
using System.Collections.Generic; // Нужно для List

namespace AstroDB.ViewModels;

public class SearchViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService;
    private readonly Action<AstroObject> _onEditRequest; // делегат для перехода

    private string _searchText = "";
    private AstroObject? _selectedObject;
    
    private Constellation? _selectedFilterConstellation;
    private ObjectType? _selectedFilterType;


    public ObservableCollection<AstroObject> AstroObjects { get; } = new();
    

    public ObservableCollection<Constellation> FilterConstellations { get; } = new();
    public ObservableCollection<ObjectType> FilterTypes { get; } = new();


    public string SearchText
    {
        get => _searchText;
        set => this.RaiseAndSetIfChanged(ref _searchText, value);
    }

    public AstroObject? SelectedObject
    {
        get => _selectedObject;
        set => this.RaiseAndSetIfChanged(ref _selectedObject, value);
    }


    public Constellation? SelectedFilterConstellation
    {
        get => _selectedFilterConstellation;
        set => this.RaiseAndSetIfChanged(ref _selectedFilterConstellation, value);
    }

    public ObjectType? SelectedFilterType
    {
        get => _selectedFilterType;
        set => this.RaiseAndSetIfChanged(ref _selectedFilterType, value);
    }

    // === КОМАНДЫ ===
    public ReactiveCommand<Unit, Task> SearchCommand { get; }
    public ReactiveCommand<Unit, Task> RefreshCommand { get; }
    public ReactiveCommand<Unit, Task> DeleteCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Task> AddToWishlistCommand { get; }

    // конструктор
    public SearchViewModel(Action<AstroObject> onEditRequest)
    {
        _dbService = new DatabaseService();
        _onEditRequest = onEditRequest;


        SearchCommand = ReactiveCommand.Create(
            PerformSearch,
            outputScheduler: RxApp.MainThreadScheduler
        );
        
        AddToWishlistCommand = ReactiveCommand.Create(AddToWishlistAsync);

        RefreshCommand = ReactiveCommand.Create(
            ResetFiltersAndSearch, 
            outputScheduler: RxApp.MainThreadScheduler
        );

        DeleteCommand = ReactiveCommand.Create(
            DeleteSelected,
            outputScheduler: RxApp.MainThreadScheduler
        );

        EditCommand = ReactiveCommand.Create(() =>
        {
            if (SelectedObject != null)
            {
                _onEditRequest(SelectedObject);
            }
        });


        _ = LoadFiltersAndData();
    }


    private async Task LoadFiltersAndData()
    {
        try 
        {
            var constellations = await _dbService.GetConstellationsAsync();
            var types = await _dbService.GetObjectTypesAsync();

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                FilterConstellations.Clear();
                foreach (var c in constellations) FilterConstellations.Add(c);

                FilterTypes.Clear();
                foreach (var t in types) FilterTypes.Add(t);
            });
            
            await PerformSearch();
        }
        catch (Exception ex) 
        { 
            Console.WriteLine($"Init Error: {ex.Message}"); 
        }
    }


    private async Task ResetFiltersAndSearch()
    {
        SearchText = "";
        SelectedFilterConstellation = null;
        SelectedFilterType = null;
        await PerformSearch();
    }

    private async Task PerformSearch()
    {
        try
        {

            var results = await _dbService.GetFilteredObjectsAsync(SearchText, SelectedFilterConstellation, SelectedFilterType);
            
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                AstroObjects.Clear();
                foreach (var item in results) AstroObjects.Add(item);
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Search Error: {ex.Message}");
        }
    }



    private async Task DeleteSelected()
    {
        if (SelectedObject == null) return;

        try
        {
            await _dbService.DeleteAstroObjectAsync(SelectedObject);

            await PerformSearch(); 
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Delete Error: {ex.Message}");
        }
    }
    
    private async Task AddToWishlistAsync()
    {
        if (SelectedObject == null) return;

        try
        {
            await _dbService.AddToWishlistAsync(SelectedObject.Id, "Добавлено из поиска");
            Console.WriteLine($"✅ Успешно добавлено: {SelectedObject.Name}");
        }
        catch (Exception ex)
        {
            var realError = ex.InnerException?.Message ?? ex.Message;
            Console.WriteLine($"❌ ОШИБКА: {realError}");
        }
    }
}
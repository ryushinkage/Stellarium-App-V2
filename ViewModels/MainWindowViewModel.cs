using System;
using AstroDB.Models; // Для Action
using ReactiveUI;

namespace AstroDB.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private int _selectedTabIndex;
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => this.RaiseAndSetIfChanged(ref _selectedTabIndex, value);
    }

        
    public SearchViewModel SearchVm { get; }
    public AddStarViewModel AddStarVm { get; }
    public VisibilityViewModel VisibilityVm { get; }
    public WishlistViewModel WishlistVm { get; } = new();
    
    public StatisticsViewModel StatisticsVm { get; }



    public event Action<AstroObject>? OpenEditWindowRequested;

    public MainWindowViewModel()
    {
        // вкладка додавання 
        
        StatisticsVm = new StatisticsViewModel();

        AddStarVm = new AddStarViewModel();
        
        // Пошук
        SearchVm = new SearchViewModel(starToEdit => 
        {
            OpenEditWindowRequested?.Invoke(starToEdit);
        });
        
        VisibilityVm = new VisibilityViewModel();
    }
}
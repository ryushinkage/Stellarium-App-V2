using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using AstroDB.Models;
using AstroDB.Services;
using Avalonia.Threading;
using ReactiveUI;

namespace AstroDB.ViewModels;

public class AddStarViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService;
    
    private int _editingStarId = 0;
    public Action? CloseAction { get; set; }

    // === ФЛАГИ ===
    private bool _isAddingConstellation;
    private string _newConstellationName = "";

    public bool IsAddingConstellation { get => _isAddingConstellation; set => this.RaiseAndSetIfChanged(ref _isAddingConstellation, value); }
    public string NewConstellationName { get => _newConstellationName; set => this.RaiseAndSetIfChanged(ref _newConstellationName, value); }

    // === ОСНОВНЫЕ ПОЛЯ ===
    private string _name = "";
    private double? _brightness;
    private double? _distance; 
    
    private int? _raH; private int? _raM; private double? _raS;   
    private int? _decD; private int? _decM; private double? _decS;  

    private Constellation? _selectedConstellation;
    private ObjectType? _selectedObjectType;
    private StarColor? _selectedStarColor;

    private string _statusMessage = "Завантаження..."; 
    private string _buttonText = "Зберегти";

    public ObservableCollection<Constellation> Constellations { get; } = new();
    public ObservableCollection<ObjectType> ObjectTypes { get; } = new();
    public ObservableCollection<StarColor> StarColors { get; } = new();

    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }
    public double? Brightness { get => _brightness; set => this.RaiseAndSetIfChanged(ref _brightness, value); }
    public double? Distance { get => _distance; set => this.RaiseAndSetIfChanged(ref _distance, value); }

    public int? RaH { get => _raH; set => this.RaiseAndSetIfChanged(ref _raH, value); }
    public int? RaM { get => _raM; set => this.RaiseAndSetIfChanged(ref _raM, value); }
    public double? RaS { get => _raS; set => this.RaiseAndSetIfChanged(ref _raS, value); }
    public int? DecD { get => _decD; set => this.RaiseAndSetIfChanged(ref _decD, value); }
    public int? DecM { get => _decM; set => this.RaiseAndSetIfChanged(ref _decM, value); }
    public double? DecS { get => _decS; set => this.RaiseAndSetIfChanged(ref _decS, value); }

    public Constellation? SelectedConstellation { get => _selectedConstellation; set => this.RaiseAndSetIfChanged(ref _selectedConstellation, value); }
    public ObjectType? SelectedObjectType { get => _selectedObjectType; set => this.RaiseAndSetIfChanged(ref _selectedObjectType, value); }
    public StarColor? SelectedStarColor { get => _selectedStarColor; set => this.RaiseAndSetIfChanged(ref _selectedStarColor, value); }

    public string StatusMessage { get => _statusMessage; set => this.RaiseAndSetIfChanged(ref _statusMessage, value); }
    public string ButtonText { get => _buttonText; set => this.RaiseAndSetIfChanged(ref _buttonText, value); }

    public ReactiveCommand<Unit, Task> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelEditCommand { get; }
    public ReactiveCommand<Unit, Unit> ToggleAddConstellationModeCommand { get; }
    public ReactiveCommand<Unit, Task> SaveNewConstellationCommand { get; }

    public AddStarViewModel()
    {
        _dbService = new DatabaseService();

        SaveCommand = ReactiveCommand.Create(SaveAstroObjectAsync, outputScheduler: RxApp.MainThreadScheduler);
        
        CancelEditCommand = ReactiveCommand.Create(() => 
        {
            ClearForm();
            CloseAction?.Invoke();
        });

        ToggleAddConstellationModeCommand = ReactiveCommand.Create(() => 
        { 
            IsAddingConstellation = !IsAddingConstellation;
            NewConstellationName = "";
        });

        SaveNewConstellationCommand = ReactiveCommand.Create(async () => 
        {
            if (string.IsNullOrWhiteSpace(NewConstellationName)) return;
            try 
            {
                var newC = await _dbService.AddConstellationAsync(NewConstellationName);
                await LoadDictionariesAsync(updateStatus: false); // Не сбиваем статус
                await Task.Delay(50);
                SelectedConstellation = Constellations.FirstOrDefault(c => c.Id == newC.Id);
                IsAddingConstellation = false;
            }
            catch (Exception ex) { StatusMessage = "Ошибка: " + ex.Message; }
        });

        // просто загружаем списки при старте, но статус ставим "Готов"
        _ = LoadDictionariesAsync(updateStatus: true);
    }
    
    public async void LoadStarForEdit(AstroObject star)
    {
        // грузим списки, но ЗАПРЕЩАЕМ им менять статус на "Готов к работе" в конце
        await LoadDictionariesAsync(updateStatus: false); 
        
        // Ждем, чтобы UI точно отрисовал списки
        await Task.Delay(50);

        _editingStarId = star.Id;
        ButtonText = "Обновить";
        
        // заполняем простые поля
        Name = star.Name;
        Brightness = star.Brightness;
        Distance = star.Distance;

        // ПАРСИНГ КООРДИНАТ (TryParse)
        // чтобы если секунд нет, программа не вылетала, а ставила null
        RaH = null; RaM = null; RaS = null;
        if (!string.IsNullOrEmpty(star.RightAscension)) {
            var p = star.RightAscension.Split(new[]{'h','m','s',' '}, StringSplitOptions.RemoveEmptyEntries);
            if(p.Length > 0 && int.TryParse(p[0], out int h)) RaH = h;
            if(p.Length > 1 && int.TryParse(p[1], out int m)) RaM = m;
            if(p.Length > 2 && double.TryParse(p[2].Replace('.',','), out double s)) RaS = s;
        }

        DecD = null; DecM = null; DecS = null;
        if (!string.IsNullOrEmpty(star.Declination)) {
            var p = star.Declination.Split(new[]{'°','′','″',' '}, StringSplitOptions.RemoveEmptyEntries);
            if(p.Length > 0 && int.TryParse(p[0], out int d)) DecD = d;
            if(p.Length > 1 && int.TryParse(p[1], out int m)) DecM = m;
            if(p.Length > 2 && double.TryParse(p[2].Replace('.',','), out double s)) DecS = s;
        }

        // ВЫБОР В СПИСКАХ ПО ID
        // мы ищем элемент в списке, у которого ID совпадает с ID звезды
        var foundConstellation = Constellations.FirstOrDefault(c => c.Id == star.ConstellationId);
        var foundType = ObjectTypes.FirstOrDefault(t => t.Id == star.ObjectTypeId);
        var foundColor = StarColors.FirstOrDefault(c => c.Id == star.StarColorId);

        // присваиваем ТОЛЬКО если нашли (иначе останется null/Выбрать...)
        if (foundConstellation != null) SelectedConstellation = foundConstellation;
        if (foundType != null) SelectedObjectType = foundType;
        if (foundColor != null) SelectedStarColor = foundColor;
        
        StatusMessage = $"Редактирование: {star.Name}";
    }

    private void ClearForm()
    {
        _editingStarId = 0;
        ButtonText = "Зберегти";
        StatusMessage = "Введіть дані";
        IsAddingConstellation = false;
        
        Name = "";
        Brightness = 0; Distance = 0;
        RaH = 0; RaM = 0; RaS = 0; DecD = 0; DecM = 0; DecS = 0;
        SelectedConstellation = null; SelectedObjectType = null; SelectedStarColor = null;
    }
    
    private async Task LoadDictionariesAsync(bool updateStatus)
    {
        try
        {
            var constellations = await _dbService.GetConstellationsAsync();
            var types = await _dbService.GetObjectTypesAsync();
            var colors = await _dbService.GetStarColorsAsync();

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                var currentConstId = SelectedConstellation?.Id;
                var currentTypeId = SelectedObjectType?.Id;
                var currentColorId = SelectedStarColor?.Id;

                Constellations.Clear();
                foreach (var i in constellations) Constellations.Add(i);
                
                ObjectTypes.Clear();
                foreach (var i in types) ObjectTypes.Add(i);
                
                StarColors.Clear();
                foreach (var i in colors) StarColors.Add(i);
                
                if (_editingStarId == 0)
                {
                    if (currentConstId != null) SelectedConstellation = Constellations.FirstOrDefault(c => c.Id == currentConstId);
                    if (currentTypeId != null) SelectedObjectType = ObjectTypes.FirstOrDefault(t => t.Id == currentTypeId);
                    if (currentColorId != null) SelectedStarColor = StarColors.FirstOrDefault(c => c.Id == currentColorId);
                }

                if (updateStatus) StatusMessage = "Готовий до роботи";
            });
        }
        catch (Exception ex) 
        { 
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = "Ошибка сети: " + ex.Message); 
        }
    }

    private async Task SaveAstroObjectAsync()
    {
        if (string.IsNullOrWhiteSpace(Name)) { await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = "❌ Введіть назву!"); return; }

        try
        {
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = "⏳ Збереження...");

            string raString = $"{RaH ?? 0}h {RaM ?? 0}m {(RaS ?? 0):0.0}s";
            string decString = $"{DecD ?? 0:+0;-0;0}° {DecM ?? 0}′ {(DecS ?? 0):0.0}″";

            var starToSave = new AstroObject
            {
                Id = _editingStarId,
                Name = Name,
                Brightness = Brightness ?? 0,
                Distance = Distance ?? 0,
                RightAscension = raString,
                Declination = decString,
                
                ConstellationId = SelectedConstellation?.Id ?? 0,
                ObjectTypeId = SelectedObjectType?.Id ?? 0,
                StarColorId = SelectedStarColor?.Id,
                
                Constellation = null, ObjectType = null, StarColor = null
            };

            if (_editingStarId == 0)
            {
                await _dbService.AddAstroObjectAsync(starToSave);
                await Dispatcher.UIThread.InvokeAsync(() => { StatusMessage = "✅ Успішно створено!"; ClearForm(); });
            }
            else
            {
                await _dbService.UpdateAstroObjectAsync(starToSave);
                await Dispatcher.UIThread.InvokeAsync(() => 
                {
                     StatusMessage = "✅ Оновлено!";
                     CloseAction?.Invoke(); 
                });
            }
        }
        catch (Exception ex)
        {
            var msg = ex.InnerException?.Message ?? ex.Message;
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = $"Ошибка: {msg}");
        }
    }
}
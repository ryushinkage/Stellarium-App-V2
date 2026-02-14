using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using AstroDB.Models;
using AstroDB.Services;
using Avalonia.Threading;
using ReactiveUI;

namespace AstroDB.ViewModels;

public class WishlistViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService;
    private readonly ObservationPlanPdfService _pdfService = new();

    public class WishlistUiItem
    {
        public WishlistEntry Entry { get; set; } = null!;

        public double Altitude { get; set; }
        public string AltitudeText => $"{Altitude:F1}°";

        public string Color => Altitude > 30 ? "#00FF00" : (Altitude > 0 ? "#FFAA00" : "#FF4444");
        public string StatusIcon => (Entry?.IsObserved ?? false) ? "✅ Видел" : "👁 Планирую";
    }

    public ObservableCollection<WishlistUiItem> WishlistItems { get; } = new();

    private double _lat = 50.45;
    private double _lon = 30.52;

    public ReactiveCommand<Unit, Task> LoadCommand { get; }
    public ReactiveCommand<WishlistUiItem, Task> RemoveCommand { get; }
    public ReactiveCommand<WishlistUiItem, Task> MarkObservedCommand { get; }
    public ReactiveCommand<WishlistUiItem, Task> SaveNoteCommand { get; }

    public WishlistViewModel()
    {
        _dbService = new DatabaseService();

        LoadCommand = ReactiveCommand.Create(LoadDataAsync);

        RemoveCommand = ReactiveCommand.Create<WishlistUiItem, Task>(async item =>
        {
            if (item?.Entry == null) return;

            await _dbService.RemoveFromWishlistAsync(item.Entry);
            WishlistItems.Remove(item);
        });

        SaveNoteCommand = ReactiveCommand.Create<WishlistUiItem, Task>(async item =>
        {
            if (item?.Entry == null) return;

            await _dbService.UpdateWishlistNoteAsync(item.Entry.Id, item.Entry.Notes);
            Console.WriteLine($"Заметка сохранена: {item.Entry.Notes}");
        });

        MarkObservedCommand = ReactiveCommand.Create<WishlistUiItem, Task>(async item =>
        {
            if (item?.Entry == null) return;

            item.Entry.IsObserved = !item.Entry.IsObserved;
            await _dbService.ToggleWishlistStatusAsync(item.Entry.Id, item.Entry.IsObserved);

            await LoadDataAsync();
        });

        LoadCommand.Execute().Subscribe();
    }

    private async Task LoadDataAsync()
    {
        var data = await _dbService.GetWishlistAsync();

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            WishlistItems.Clear();
            var now = DateTime.Now;

            foreach (var entry in data)
            {
                if (entry.AstroObject == null) continue;

                var calc = AstroCalculator.CalculatePosition(entry.AstroObject, _lat, _lon, now);

                WishlistItems.Add(new WishlistUiItem
                {
                    Entry = entry,
                    Altitude = calc.altitude
                });
            }

            var sorted = WishlistItems
                .OrderBy(x => x.Entry.IsObserved)
                .ThenByDescending(x => x.Altitude)
                .ToList();

            WishlistItems.Clear();
            foreach (var s in sorted)
                WishlistItems.Add(s);
        });
    }
    
    public async Task ExportObservationPlanPdfAsync(string filePath, double minAltitude = 0, bool onlyNotObserved = true)
    {
        var snapshot = WishlistItems.ToList();

        var filtered = snapshot
            .Where(x => x.Entry?.AstroObject != null)
            .Where(x => x.Altitude >= minAltitude);

        if (onlyNotObserved)
            filtered = filtered.Where(x => !x.Entry.IsObserved);

        var rows = filtered
            .OrderByDescending(x => x.Altitude)
            .Select(x => new ObservationPlanPdfService.PlanRow(
                Name: x.Entry.AstroObject!.Name,
                Constellation: x.Entry.AstroObject!.Constellation?.Name,
                ObjectType: x.Entry.AstroObject!.ObjectType?.Name,
                Altitude: x.Altitude,
                IsObserved: x.Entry.IsObserved,
                Notes: x.Entry.Notes
            ))
            .ToList();

        var now = DateTime.Now;

        await Task.Run(() =>
        {
            _pdfService.ExportPlan(filePath, rows, _lat, _lon, now);
        });
        
        OpenPdf(filePath);
    }

    private static void OpenPdf(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось открыть PDF: {ex.Message}");
        }
    }
}

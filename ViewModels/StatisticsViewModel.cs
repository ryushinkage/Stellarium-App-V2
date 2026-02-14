using System;
using System.Diagnostics;
using System.Reactive;
using System.Threading.Tasks;
using AstroDB.Models;
using AstroDB.Models.Stats;
using AstroDB.Services;
using ReactiveUI;

namespace AstroDB.ViewModels;

public sealed class StatisticsViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService;
    private readonly StatisticsService _statsService;
    private readonly StatisticsPdfService _pdfService = new();

    private ObservationStats _stats = new(
        Total: 0,
        Observed: 0,
        Planned: 0,
        ObservedPercent: 0,
        TopConstellations: Array.Empty<StatRow>(),
        TopTypes: Array.Empty<StatRow>(),
        AltitudeDistribution: Array.Empty<StatRow>()
    );

    public ObservationStats Stats
    {
        get => _stats;
        private set => this.RaiseAndSetIfChanged(ref _stats, value);
    }

    public ReactiveCommand<Unit, Task> LoadStatsCommand { get; }

    public StatisticsViewModel()
    {
        _dbService = new DatabaseService();
        _statsService = new StatisticsService(_dbService);

        LoadStatsCommand = ReactiveCommand.Create(LoadAsync);
        LoadStatsCommand.Execute().Subscribe();
    }

    private async Task LoadAsync()
    {
        Stats = await _statsService.BuildWishlistStatsAsync();
    }

    public async Task ExportStatsPdfAsync(string filePath)
    {
        var snapshot = Stats;
        var now = DateTime.Now;

        await Task.Run(() => { _pdfService.Export(filePath, snapshot, now); });
        
        OpenPdf(filePath);
    }

    private void OpenPdf(string path)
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

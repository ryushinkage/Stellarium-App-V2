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

public class VisibilityViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService;

    // данные
    private DateTimeOffset? _selectedDate = DateTimeOffset.Now;
    private TimeSpan? _selectedTime = DateTime.Now.TimeOfDay;
    
    // координаты Киева по умолчанию 
    private double _observerLat = 50.4501; 
    private double _observerLon = 30.5234;

    private AstroObject? _selectedObject;
    private string _resultText = "Виберіть об'єкт та натисніть розрахувати";

    public ObservableCollection<AstroObject> AstroObjects { get; } = new();

    public DateTimeOffset? SelectedDate { get => _selectedDate; set => this.RaiseAndSetIfChanged(ref _selectedDate, value); }
    public TimeSpan? SelectedTime { get => _selectedTime; set => this.RaiseAndSetIfChanged(ref _selectedTime, value); }
    public double ObserverLat { get => _observerLat; set => this.RaiseAndSetIfChanged(ref _observerLat, value); }
    public double ObserverLon { get => _observerLon; set => this.RaiseAndSetIfChanged(ref _observerLon, value); }
    
    public AstroObject? SelectedObject { get => _selectedObject; set => this.RaiseAndSetIfChanged(ref _selectedObject, value); }
    public string ResultText { get => _resultText; set => this.RaiseAndSetIfChanged(ref _resultText, value); }

    public ReactiveCommand<Unit, Unit> CalculateCommand { get; }

    public VisibilityViewModel()
    {
        _dbService = new DatabaseService();
        CalculateCommand = ReactiveCommand.Create(CalculateVisibility);
        _ = LoadStarsAsync();
    }

    private async Task LoadStarsAsync()
    {
        try
        {
            var stars = await _dbService.GetAstroObjectsAsync();
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                AstroObjects.Clear();
                foreach (var star in stars) AstroObjects.Add(star);
            });
        }
        catch (Exception ex) { ResultText = "Ошибка БД: " + ex.Message; }
    }

    private void CalculateVisibility()
    {
        if (SelectedObject == null || SelectedDate == null || SelectedTime == null)
        {
            ResultText = "❌ Заповніть усі поля!";
            return;
        }
        
        DateTime date = SelectedDate.Value.Date;
        TimeSpan time = SelectedTime.Value;
        
        DateTime localDt = date + time;
        DateTime utcDt = localDt.ToUniversalTime(); 

        // парсим координаты звезды (RA и Dec)

        double raHours = ParseRaToHours(SelectedObject.RightAscension);
        // Dec у нас в формате "07° 24′ 25″", переводим в Градусы
        double decDeg = ParseDecToDegrees(SelectedObject.Declination);

        // считаем звездное время (LST - Local Sidereal Time)
        double lstHours = CalculateLST(utcDt, ObserverLon);

        // считаем Часовой Угол (Hour Angle)
        // HA = LST - RA
        double haHours = lstHours - raHours;
        if (haHours < 0) haHours += 24;
        
        // Переводим HA в градусы (1 час = 15 градусов)
        double haDeg = haHours * 15.0;

        // финальная формула Высоты (Altitude)
        double altRad = Math.Asin(
            Math.Sin(DegToRad(decDeg)) * Math.Sin(DegToRad(ObserverLat)) +
            Math.Cos(DegToRad(decDeg)) * Math.Cos(DegToRad(ObserverLat)) * Math.Cos(DegToRad(haDeg))
        );

        double currentAlt = RadToDeg(altRad);
        
        // максимальная высота (в кульминации)
        // h = 90 - Lat + Dec
        double maxAlt = 90 - ObserverLat + decDeg;

        // Оформление
        string status = currentAlt > 0 ? "ВИДИМИЙ НАД ГОРИЗОНТОМ" : "СКРИТИЙ ЗА ГОРИЗОНТОМ";
        string colorEmoji = currentAlt > 0 ? "🟢" : "🔴";

        ResultText = $"""
                     📅 Розрахунок на (UTC): {utcDt:HH:mm}
                     🌍 Координати: {ObserverLat:F2}, {ObserverLon:F2}
                     
                     ⭐ Об'єкт: {SelectedObject.Name}
                     RA: {raHours:F2}h | Dec: {decDeg:F2}°
                     
                     📐 Макс. висота: {maxAlt:F1}°
                     👀 Поточна висота: {currentAlt:F1}°
                     
                     {colorEmoji} {status}
                     """;
    }
    

    // расчет звездного времени (LST) для данной долготы и времени
    private double CalculateLST(DateTime utcTime, double longitude)
    {
        // Дни с J2000.0 (1 янв 2000 12:00 UTC)
        DateTime j2000 = new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        double daysSinceJ2000 = (utcTime - j2000).TotalDays;

        // GMST (Greenwich Mean Sidereal Time) формула
        double gmst = 18.697374558 + 24.06570982441908 * daysSinceJ2000;
        
        // Нормализуем в 0-24
        gmst = gmst % 24;
        if (gmst < 0) gmst += 24;

        // LST = GMST + Longitude (в часах)
        // Долгота в градусах, 15 градусов = 1 час
        double lst = gmst + (longitude / 15.0);
        
        lst = lst % 24;
        if (lst < 0) lst += 24;

        return lst;
    }

    // === ПАРСЕРЫ ===

    private double ParseRaToHours(string ra)
    {
        // Формат: "5h 55m 10.2s" -> часы (double)
        try {
            var parts = ra.Split(new[] { 'h', 'm', 's', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            double h = parts.Length > 0 ? double.Parse(parts[0]) : 0;
            double m = parts.Length > 1 ? double.Parse(parts[1]) : 0;
            double s = parts.Length > 2 ? double.Parse(parts[2].Replace('.', ',')) : 0;
            return h + (m / 60.0) + (s / 3600.0);
        } catch { return 0; }
    }

    private double ParseDecToDegrees(string dec)
    {
        // Формат: "7° 24′ 25″" -> градусы (double)
        try {
            var parts = dec.Split(new[] { '°', '′', '″', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            double d = parts.Length > 0 ? double.Parse(parts[0]) : 0;
            double m = parts.Length > 1 ? double.Parse(parts[1]) : 0;
            double s = parts.Length > 2 ? double.Parse(parts[2].Replace('.', ',')) : 0;
            
            if (d < 0) return d - (m / 60.0) - (s / 3600.0);
            return d + (m / 60.0) + (s / 3600.0);
        } catch { return 0; }
    }

    // Хелперы для радианов
    private double DegToRad(double degrees) => degrees * Math.PI / 180.0;
    private double RadToDeg(double radians) => radians * 180.0 / Math.PI;
}
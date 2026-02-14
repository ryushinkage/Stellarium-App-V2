using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.ReactiveUI;
using AstroDB.Models;
using AstroDB.ViewModels;
using ReactiveUI;

namespace AstroDB.Views;

public partial class MainWindow : Window
{
    // Список зірок для анімації
    private readonly List<StarShape> _stars = new();
    private readonly Random _rnd = new();
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();
        
        // Таймер анімації (30 FPS)
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(33) 
        };
        _timer.Tick += (sender, e) => AnimateStars();
        
        // Запускаємо генерацію зірок після завантаження вікна
        Loaded += (s, e) => 
        {
            GenerateStars();
            _timer.Start();
        };
    }

    private void GenerateStars()
    {
        var canvas = this.FindControl<Canvas>("StarCanvas");
        if (canvas == null) return;

        // Генеруємо 100 зірок
        for (int i = 0; i < 100; i++)
        {
            var size = _rnd.NextDouble() * 3 + 1; // Розмір від 1 до 4 пікселів
            var star = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = Brushes.White,
                Opacity = _rnd.NextDouble() // Різна прозорість
            };

            // Випадкова позиція
            double x = _rnd.Next((int)Bounds.Width);
            double y = _rnd.Next((int)Bounds.Height);

            Canvas.SetLeft(star, x);
            Canvas.SetTop(star, y);

            canvas.Children.Add(star);
            
            // Запам'ятовуємо зірку і її швидкість
            _stars.Add(new StarShape 
            { 
                Shape = star, 
                Speed = _rnd.NextDouble() * 0.5 + 0.1 // Швидкість
            });
        }
    }

    private void AnimateStars()
    {
        foreach (var star in _stars)
        {
            // Рухаємо вгору (або вниз, якщо поміняти + на -)
            double currentY = Canvas.GetTop(star.Shape);
            currentY -= star.Speed; 

            // Якщо вилетіла за екран — повертаємо вниз
            if (currentY < -5)
            {
                currentY = Bounds.Height;
                Canvas.SetLeft(star.Shape, _rnd.Next((int)Bounds.Width));
            }

            Canvas.SetTop(star.Shape, currentY);
            
            // Ефект мерехтіння
            if (_rnd.Next(50) == 0) 
            {
                star.Shape.Opacity = _rnd.NextDouble();
            }
        }
    }
    
    // Клас-обгортка для зірки
    private class StarShape
    {
        public Ellipse Shape { get; set; } = null!;
        public double Speed { get; set; }
    }

    // --- ЛОГІКА ВІДКРИТТЯ ВІКНА (залишається як була) ---
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is MainWindowViewModel vm)
        {
            vm.OpenEditWindowRequested += OpenEditWindow;
        }
    }

    private void OpenEditWindow(AstroObject star)
    {
        var editVm = new AddStarViewModel();
        editVm.LoadStarForEdit(star);
        var editWindow = new EditStarWindow { DataContext = editVm };
        editVm.CloseAction = () => 
        {
            editWindow.Close(); 
            if (DataContext is MainWindowViewModel mainVm) mainVm.SearchVm.RefreshCommand.Execute().Subscribe();
        };
        editWindow.ShowDialog(this);
    }
}
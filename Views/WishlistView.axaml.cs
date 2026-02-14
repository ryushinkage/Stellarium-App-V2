using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AstroDB.ViewModels;

namespace AstroDB.Views;

public partial class WishlistView : UserControl
{
    public WishlistView()
    {
        InitializeComponent();
    }

    private async void ExportPdf_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not WishlistViewModel vm)
            return;

        var dialog = new SaveFileDialog
        {
            Title = "Зберегти план спостережень (PDF)",
            InitialFileName = $"observation_plan_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
            Filters =
            {
                new FileDialogFilter { Name = "PDF", Extensions = { "pdf" } }
            }
        };

        var window = this.GetVisualRoot() as Window;
        var path = await dialog.ShowAsync(window);

        if (string.IsNullOrWhiteSpace(path))
            return;

        // ✅ Экспорт "как на экране":
        // - включаем и observed, и planned
        // - включаем объекты ниже горизонта тоже
        await vm.ExportObservationPlanPdfAsync(
            filePath: path,
            minAltitude: -90,
            onlyNotObserved: false
        );
    }
}
using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AstroDB.ViewModels;

namespace AstroDB.Views;

public partial class StatisticsView : UserControl
{
    public StatisticsView()
    {
        InitializeComponent();

    }

    private async void ExportPdf_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not StatisticsViewModel vm)
            return;

        var dialog = new SaveFileDialog
        {
            Title = "Сохранить статистику (PDF)",
            InitialFileName = $"stats_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
            Filters =
            {
                new FileDialogFilter { Name = "PDF", Extensions = { "pdf" } }
            }
        };

        var window = this.GetVisualRoot() as Window;
        var path = await dialog.ShowAsync(window);

        if (string.IsNullOrWhiteSpace(path))
            return;

        await vm.ExportStatsPdfAsync(path);
    }
}
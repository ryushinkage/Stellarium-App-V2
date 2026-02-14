using System;
using System.IO;
using AstroDB.Models;
using AstroDB.Models.Stats;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AstroDB.Services;

public sealed class StatisticsPdfService
{
    public void Export(string filePath, ObservationStats stats, DateTime generatedAtLocal)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("filePath is empty", nameof(filePath));

        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);

                page.Header().Column(col =>
                {
                    col.Item().Text("📊 Статистика наблюдений (Wishlist)")
                        .FontSize(18)
                        .SemiBold();

                    col.Item().Text($"Сгенерировано: {generatedAtLocal:yyyy-MM-dd HH:mm}")
                        .FontSize(10);

                    col.Item().PaddingTop(8).LineHorizontal(1);
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text($"Всего в wishlist: {stats.Total}").FontSize(12);
                    col.Item().Text($"Наблюдено: {stats.Observed} ({stats.ObservedPercent:F1}%)").FontSize(12);
                    col.Item().Text($"В планах: {stats.Planned}").FontSize(12);

                    col.Item().PaddingTop(8).Text("Топ созвездий").FontSize(13).SemiBold();
                    col.Item().Element(c => TopTable(c, stats.TopConstellations));

                    col.Item().PaddingTop(8).Text("Топ типов объектов").FontSize(13).SemiBold();
                    col.Item().Element(c => TopTable(c, stats.TopTypes));

                    col.Item().PaddingTop(8).Text("Распределение по высоте (Altitude)").FontSize(13).SemiBold();
                    foreach (var r in stats.AltitudeDistribution)
                    {
                        col.Item().Text($"{r.Name,-8} | {new string('█', r.Count)} ({r.Count})")
                            .FontSize(10);
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(9));
                    text.Span("AstroDB • ");
                    text.Span("Statistics report");
                });
            });
        }).GeneratePdf(filePath);
    }

    private static IContainer TopTable(IContainer container, System.Collections.Generic.IReadOnlyList<StatRow> rows)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(3);
                columns.RelativeColumn(1);
            });

            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).Text("Название");
                header.Cell().Element(HeaderCell).AlignRight().Text("Кол-во");
            });

            if (rows.Count == 0)
            {
                table.Cell().Element(BodyCell).Text("-");
                table.Cell().Element(BodyCell).AlignRight().Text("-");
            }
            else
            {
                foreach (var r in rows)
                {
                    table.Cell().Element(BodyCell).Text(r.Name);
                    table.Cell().Element(BodyCell).AlignRight().Text(r.Count.ToString());
                }
            }

            static IContainer HeaderCell(IContainer c) =>
                c.DefaultTextStyle(x => x.FontSize(10).SemiBold())
                 .PaddingVertical(6)
                 .PaddingHorizontal(4)
                 .Background("#EEEEEE")
                 .Border(1)
                 .BorderColor("#CCCCCC");

            static IContainer BodyCell(IContainer c) =>
                c.DefaultTextStyle(x => x.FontSize(10))
                 .PaddingVertical(5)
                 .PaddingHorizontal(4)
                 .BorderBottom(1)
                 .BorderColor("#E0E0E0");
        });

        return container;
    }
}

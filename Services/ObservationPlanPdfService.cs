using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AstroDB.Services;

public sealed class ObservationPlanPdfService
{
    public sealed record PlanRow(
        string Name,
        string? Constellation,
        string? ObjectType,
        double Altitude,
        bool IsObserved,
        string? Notes
    );

    public void ExportPlan(
        string filePath,
        IEnumerable<PlanRow> rows,
        double latitude,
        double longitude,
        DateTime generatedAtLocal
    )
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("filePath is empty", nameof(filePath));

        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var data = rows.ToList();

        // QuestPDF иногда ругается, если не выставить лицензию (Community — норм для учебных проектов)
        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);

                page.Header().Column(col =>
                {
                    col.Item().Text("📋 План наблюдений (Wishlist)")
                        .FontSize(18)
                        .SemiBold();

                    col.Item().Text($"Сгенерировано: {generatedAtLocal:yyyy-MM-dd HH:mm}")
                        .FontSize(10);

                    col.Item().Text($"Локация: lat {latitude:F2}, lon {longitude:F2}")
                        .FontSize(10);

                    col.Item().PaddingTop(8).LineHorizontal(1);
                });

                page.Content().PaddingTop(10).Table(table =>
                {
                    // Колонки (под A4)
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2.2f); // Name
                        columns.RelativeColumn(1.2f); // Constellation
                        columns.RelativeColumn(1.1f); // Type
                        columns.RelativeColumn(0.8f); // Alt
                        columns.RelativeColumn(1.0f); // Status
                        columns.RelativeColumn(2.7f); // Notes
                    });

                    // Шапка
                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCell).Text("Объект");
                        header.Cell().Element(HeaderCell).Text("Созвездие");
                        header.Cell().Element(HeaderCell).Text("Тип");
                        header.Cell().Element(HeaderCell).AlignRight().Text("Alt");
                        header.Cell().Element(HeaderCell).Text("Статус");
                        header.Cell().Element(HeaderCell).Text("Заметки");
                    });

                    // Строки
                    foreach (var r in data)
                    {
                        table.Cell().Element(BodyCell).Text(r.Name);

                        table.Cell().Element(BodyCell).Text(r.Constellation ?? "-");

                        table.Cell().Element(BodyCell).Text(r.ObjectType ?? "-");

                        table.Cell().Element(BodyCell).AlignRight().Text($"{r.Altitude:F1}°");

                        table.Cell().Element(BodyCell).Text(r.IsObserved ? "✅ Видел" : "👁 Планирую");

                        table.Cell().Element(BodyCell).Text(string.IsNullOrWhiteSpace(r.Notes) ? "-" : r.Notes);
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

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(9));
                        text.Span("AstroDB • ");
                        text.Span("PDF export");
                    });
            });
        }).GeneratePdf(filePath);
    }
}

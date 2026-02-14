using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AstroDB.Models;

public class Constellation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty; // Назва

    public string Abbreviation { get; set; } = string.Empty; // Абревіатура

    public double Area { get; set; } // Площа

    public double AverageDistance { get; set; } // Середня_відстань (в схеме double)

    public int StarCount { get; set; } // Кількість_зірок

    // Связь: Одно созвездие содержит много объектов
    public virtual ICollection<AstroObject> AstroObjects { get; set; } = new List<AstroObject>();
}
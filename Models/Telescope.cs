using System.ComponentModel.DataAnnotations;

namespace AstroDB.Models;

public class Telescope
{
    [Key]
    public int Id { get; set; }

    public string ModelName { get; set; } = string.Empty; // Назва_моделі
    public int Aperture { get; set; } // Апертура (мм)
    public int FocalLength { get; set; } // Фокусна_відстань
    public string TelescopeType { get; set; } = string.Empty; // Тип_телескопа
}
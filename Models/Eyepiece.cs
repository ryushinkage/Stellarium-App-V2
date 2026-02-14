using System.ComponentModel.DataAnnotations;

namespace AstroDB.Models;

public class Eyepiece
{
    [Key]
    public int Id { get; set; }

    public string ModelName { get; set; } = string.Empty; // Назва_моделі
    public int FocalLength { get; set; } // Фокусна_відстань
    public double FieldOfView { get; set; } // Поле_зору
    public int EyeRelief { get; set; } // Винос_зіниці
}
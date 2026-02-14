using System;
using System.ComponentModel.DataAnnotations;

namespace AstroDB.Models;

public class ObservationSession
{
    [Key]
    public int Id { get; set; }

    public DateTime SessionDate { get; set; } // Дата (DateTime)

    public string Location { get; set; } = string.Empty; // Місце
    public string Conditions { get; set; } = string.Empty; // Умови
    public string AtmosphereQuality { get; set; } = string.Empty; // Якість_атмосфери
}
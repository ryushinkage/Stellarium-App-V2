using System.Collections.Generic; 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AstroDB.Models;

public sealed class AstroObject
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public double Brightness { get; set; }

    public double Distance { get; set; }

    public string RightAscension { get; set; } = string.Empty;

    public string Declination { get; set; } = string.Empty; 
    

    // --- Внешние ключи ---

    public int ConstellationId { get; set; }
    
    public int ObjectTypeId { get; set; }

    public int? StarColorId { get; set; } 


   
    
    public Constellation? Constellation { get; set; }
    public ObjectType? ObjectType { get; set; }
    public StarColor? StarColor { get; set; }
    
}
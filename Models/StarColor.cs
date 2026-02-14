using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AstroDB.Models;

[Table("StarColors")]
public class StarColor
{
    [Key]
    public int Id { get; set; }

    public string ColorName { get; set; } = string.Empty;

    public string? SpectralClass { get; set; }
    
    public string? TempRange { get; set; } 

    // 👇 И ТУТ ТОЖЕ (?)
    public string? Characteristics { get; set; } 

    public virtual ICollection<AstroObject> AstroObjects { get; set; } = new List<AstroObject>();
}
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AstroDB.Models;

[Table("ObjectTypes")]
public class ObjectType
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
    
    public string? Example { get; set; }

    public string? MainComposition { get; set; }

    public virtual ICollection<AstroObject> AstroObjects { get; set; } = new List<AstroObject>();
}
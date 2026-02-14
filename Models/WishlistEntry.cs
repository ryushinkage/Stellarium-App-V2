using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AstroDB.Models;

public sealed class WishlistEntry
{
    [Key]
    public int Id { get; set; }

    public DateTime AddedDate { get; set; } = DateTime.UtcNow;

    public string Notes { get; set; } = ""; 

    public bool IsObserved { get; set; } = false; 

 
    public int AstroObjectId { get; set; }
    
    [ForeignKey(nameof(AstroObjectId))]
    public AstroObject? AstroObject { get; set; }
}
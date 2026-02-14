using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AstroDB.Models;

public class LogEntry
{
    [Key]
    public int Id { get; set; }

    public DateTime ObservationTime { get; set; } // Час
    public string Notes { get; set; } = string.Empty; // Нотатки
    
    
    public int SessionId { get; set; }
    [ForeignKey(nameof(SessionId))]
    public virtual ObservationSession? Session { get; set; }

    public int AstroObjectId { get; set; } // В схеме ObjectId
    [ForeignKey(nameof(AstroObjectId))]
    public virtual AstroObject? AstroObject { get; set; }

    public int TelescopeId { get; set; }
    [ForeignKey(nameof(TelescopeId))]
    public virtual Telescope? Telescope { get; set; }

    public int EyepieceId { get; set; }
    [ForeignKey(nameof(EyepieceId))]
    public virtual Eyepiece? Eyepiece { get; set; }
}
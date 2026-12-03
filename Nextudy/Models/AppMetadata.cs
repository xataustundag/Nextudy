using System.ComponentModel.DataAnnotations;

namespace Nextudy.Models;

/// <summary>Key/value markers about the database itself. Used to confirm a database is the dedicated local demo database before a reset.</summary>
public class AppMetadata
{
    [Key, StringLength(100)]
    public string Key { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Value { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

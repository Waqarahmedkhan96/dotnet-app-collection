using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace Entities;

public class Player
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Key, Range(1, 99)] // PK
    public int ShirtNumber { get; set; }
    public Decimal Salary { get; set; }
    public int GoalsThisSeason { get; set; }

    [Required]
    public string Position { get; set; } = string.Empty;
    // Navigation property, Foreign key
    public Team? Team { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Team
{
    [Key]
    public string TeamName { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string? NameOfCoach { get; set; }
    public int Ranking { get; set; }

    // Navigation property
    public List<Player> Players { get; set; } = new List<Player>();
}
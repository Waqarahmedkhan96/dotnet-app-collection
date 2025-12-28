using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Toy
{
    public int Id { get; set; } // PK

    [Required, MaxLength(20)]
    public string Name { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }

    public int ChildId { get; set; }      // FK
    public Child? Child { get; set; }
}

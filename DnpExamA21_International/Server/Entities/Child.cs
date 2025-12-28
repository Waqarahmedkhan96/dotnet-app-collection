using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Child
{
    public int Id { get; set; } // PK

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, Range(3, 6)]
    public int Age { get; set; }

    [Required]
    public Gender Gender { get; set; }

    public ICollection<Toy> Toys { get; set; } = new List<Toy>();
}

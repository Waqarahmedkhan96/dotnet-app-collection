using System.ComponentModel.DataAnnotations;

namespace ApiContracts;

// Create request
public class CreateChildDto
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, Range(3, 6)]
    public int Age { get; set; }

    [Required]
    public GenderDto Gender { get; set; }
}

// Get response
public class ChildDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public GenderDto Gender { get; set; }
}

// Update request
public class UpdateChildDto
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, Range(3, 6)]
    public int Age { get; set; }

    [Required]
    public GenderDto Gender { get; set; }
}

// Delete request
public class DeleteChildDto
{
    [Required]
    public int Id { get; set; }
}

// Id list
public class ChildIdDto
{
    public int Id { get; set; }
}

// Filter query
public class ChildToyFilterDto
{
    // Empty = all genders
    public GenderDto? Gender { get; set; }

    // null = all, true = only favorites, false = only non-favorites
    public bool? IsFavorite { get; set; }
}

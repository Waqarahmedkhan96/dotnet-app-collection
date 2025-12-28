using System;
using System.ComponentModel.DataAnnotations;

namespace ApiContracts;

// Create Toy
public class CreateToyDto
{
    [Required, MaxLength(20)]
    public string Name { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
      [Required]
    public int ChildId { get; set; }
}

// Get Toy
public class ToyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public int ChildId { get; set; }
}

// Update Toy
public class UpdateToyDto
{
    [Required, MaxLength(20)]
    public string Name { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    [Required]
    public int ChildId { get; set; }
}

// Delete Toy
public class DeleteToyDto
{
    [Required]
    public int Id { get; set; }
}

// Child with Toys Overview
public class ChildWithToysDto
{
    public int ChildId { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public ToyDto[] Toys { get; set; } = Array.Empty<ToyDto>();
}
namespace ApiContracts;

// Create a DTO for Player entity
public class CreatePlayerDto
{
    public string Name { get; set; } = string.Empty;
    public int ShirtNumber { get; set; }
    public Decimal Salary { get; set; }
    public int GoalsThisSeason { get; set; }
    public string? Position { get; set; } = string.Empty;
    public string? TeamName { get; set; } = string.Empty;
}

// Get DTO
public class PlayerDto
{
    public string Name { get; set; } = string.Empty;
    public int ShirtNumber { get; set; }
    public Decimal Salary { get; set; }
    public int GoalsThisSeason { get; set; }
    public string? Position { get; set; } = string.Empty;
    public string? TeamName { get; set; } = string.Empty;
}

// Update DTO
public class UpdatePlayerDto
{
    public Decimal Salary { get; set; }
    public int GoalsThisSeason { get; set; }
    public string? TeamName { get; set; } = string.Empty;
}

// Delete DTO
public class DeletePlayerDto
{
    public string Name { get; set; } = string.Empty;
}
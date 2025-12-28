namespace ApiContracts;


// Create a DTO for Team entity

public class CreateTeamDto
{
    public string TeamName { get; set; } = string.Empty;
    public string? NameOfCoach { get; set; }
    public int Ranking { get; set; }
}

// Get DTO
public class TeamDto
{
    public string TeamName { get; set; } = string.Empty;
    public string? NameOfCoach { get; set; }
    public int Ranking { get; set; }
    public List<PlayerDto> Players { get; set; } = new();
}

// Update DTO
public class UpdateTeamDto
{
    public string? NameOfCoach { get; set; }
    public int Ranking { get; set; }
}

// Delete DTO
public class DeleteTeamDto
{
    public string TeamName { get; set; } = string.Empty;
}


using ApiContracts;
using Entities;

namespace WebApi.Mappers;

public static class PlayerMapper
{
    public static PlayerDto ToDto(Player player) => new()
    {
        Name = player.Name,
        ShirtNumber = player.ShirtNumber,
        Salary = player.Salary,
        GoalsThisSeason = player.GoalsThisSeason,
        Position = player.Position,
        TeamName = player.Team?.TeamName
    };

    public static Player FromCreateDto(CreatePlayerDto dto, Team team) => new()
    {
        ShirtNumber = dto.ShirtNumber,
        Name = dto.Name,
        Salary = dto.Salary,
        GoalsThisSeason = dto.GoalsThisSeason,
        Position = dto.Position!,
        Team = team
    };

    public static void ApplyUpdateDto(Player player, UpdatePlayerDto dto, Team team)
    {
        player.Salary = dto.Salary;
        player.GoalsThisSeason = dto.GoalsThisSeason;
        player.Team = team;
    }
}

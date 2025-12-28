using ApiContracts;
using Entities;

namespace WebApi.Mappers;

public static class TeamMapper
{
    public static TeamDto ToDto(Team team) => new()
    {
        TeamName = team.TeamName,
        NameOfCoach = team.NameOfCoach,
        Ranking = team.Ranking
    };

    public static Team FromCreateDto(CreateTeamDto dto) => new()
    {
        TeamName = dto.TeamName,
        NameOfCoach = dto.NameOfCoach!,
        Ranking = dto.Ranking
    };

    public static void ApplyUpdateDto(Team team, UpdateTeamDto dto)
    {
        team.NameOfCoach = dto.NameOfCoach!;
        team.Ranking = dto.Ranking;
    }
}

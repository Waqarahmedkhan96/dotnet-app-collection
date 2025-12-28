using ApiContracts;
namespace BlazorApp.Services.Interfaces;

    public interface ITeamService
    {
       Task CreateTeamAsync(CreateTeamDto teamDto);
       Task<List<TeamDto>> GetAllTeamsAsync();
    }

using System.Net.Http.Json;
using ApiContracts;
using BlazorApp.Services.Interfaces;

namespace BlazorApp.Services.Implementation;

public class TeamService : ITeamService
{
    private readonly HttpClient _httpClient;

    public TeamService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task CreateTeamAsync(CreateTeamDto teamDto)
    {
        var response = await _httpClient.PostAsJsonAsync("teams", teamDto);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<TeamDto>> GetAllTeamsAsync()
    {
        var teams = await _httpClient.GetFromJsonAsync<List<TeamDto>>("teams");
        return teams ?? new List<TeamDto>();
    }
}
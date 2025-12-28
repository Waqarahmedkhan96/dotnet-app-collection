using System.Net.Http.Json;
using ApiContracts;
using BlazorApp.Services.Interfaces;

namespace BlazorApp.Services.Implementation;

public class  PlayerService : IPlayerService
{
    private readonly HttpClient _httpClient;

    public PlayerService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task CreatePlayerAsync(CreatePlayerDto playerDto)
    {
        var response = await _httpClient.PostAsJsonAsync("players", playerDto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeletePlayerAsync(int shirtNumber)
    {
        var response = await _httpClient.DeleteAsync($"players/{shirtNumber}");
        response.EnsureSuccessStatusCode();
    }
}
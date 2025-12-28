using System.Net.Http.Json;
using ApiContracts;
using BlazorApp.Services.Interfaces;

namespace BlazorApp.Services.Implementation;

public class ToyService : IToyService
{
    private readonly HttpClient _httpClient;

    public ToyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Create toy
    public async Task<ToyDto?> CreateForChildAsync(int childId, CreateToyDto dto)
    {
        var res = await _httpClient.PostAsJsonAsync($"Toy/owner/{childId}", dto);
        if (!res.IsSuccessStatusCode) return null;

        return await res.Content.ReadFromJsonAsync<ToyDto>();
    }

    // Delete toy
    public async Task DeleteAsync(int toyId)
    {
        await _httpClient.DeleteAsync($"Child/Toys/{toyId}");
    }
}

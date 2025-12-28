using BlazorApp.Services.Interfaces;
using ApiContracts;
using System.Net.Http.Json;

namespace BlazorApp.Services.Implementation;

public class ChildService : IChildService
{
    private readonly HttpClient _httpClient;

    public ChildService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // POST /Child
    public async Task<ChildDto?> CreateChildAsync(CreateChildDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("Child", dto);

        if (!response.IsSuccessStatusCode)
        {
            // Helps you debug in exam + dev
            var body = await response.Content.ReadAsStringAsync();
            throw new Exception($"POST /Child failed: {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
        }

        return await response.Content.ReadFromJsonAsync<ChildDto>();
    }

    // GET /Child/ids
    public async Task<List<int>> GetChildIdsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<int>>("Child/ids") ?? new List<int>();
    }

    // GET /Child/with-toys?gender=0&isFavorite=true
    public async Task<List<ChildWithToysDto>> GetWithToysAsync(GenderDto? gender, bool? isFavorite)
    {
        var query = new List<string>();

        if (gender != null) query.Add($"gender={(int)gender.Value}"); // 0/1
        if (isFavorite != null) query.Add($"isFavorite={isFavorite.Value.ToString().ToLower()}");

        var url = "Child/with-toys" + (query.Count > 0 ? "?" + string.Join("&", query) : "");

        return await _httpClient.GetFromJsonAsync<List<ChildWithToysDto>>(url)
               ?? new List<ChildWithToysDto>();
    }
}

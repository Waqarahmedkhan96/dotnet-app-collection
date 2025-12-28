using ApiContracts;

namespace BlazorApp.Services.Interfaces;

public interface IChildService
{
    // Create child
    Task<ChildDto?> CreateChildAsync(CreateChildDto dto);

    // Child ids
    Task<List<int>> GetChildIdsAsync();

    // Overview list
    Task<List<ChildWithToysDto>> GetWithToysAsync(GenderDto? gender, bool? isFavorite);
}

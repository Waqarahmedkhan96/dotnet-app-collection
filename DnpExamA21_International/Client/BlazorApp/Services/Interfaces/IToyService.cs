using ApiContracts;

namespace BlazorApp.Services.Interfaces;

public interface IToyService
{
    // Create toy
    Task<ToyDto?> CreateForChildAsync(int childId, CreateToyDto dto);

    // Delete toy
    Task DeleteAsync(int toyId);
}

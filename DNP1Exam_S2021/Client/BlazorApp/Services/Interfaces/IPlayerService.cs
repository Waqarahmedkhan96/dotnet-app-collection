using ApiContracts;

namespace BlazorApp.Services.Interfaces;
public interface IPlayerService
{
    // Create player
    Task CreatePlayerAsync(CreatePlayerDto playerDto);
    // Delete player
    Task DeletePlayerAsync(int shirtNumber);
}
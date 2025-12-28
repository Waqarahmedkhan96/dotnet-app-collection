using Entities;

namespace EfcRepositories;

public interface IPlayerRepository
{
    // Create
    Task<Player> CreatePlayerAsync(Player player);

    // Read
    Task<List<int>> GetByShirtNumberAsync();
    Task<Player?> GetByShirtNumberAsync(int ShirtNumber);

    // Update Player
  Task UpdatePlayerAsync(int shirtNumber, decimal salary, int goals, Team team);

    // Update
    Task UpdatePlayerPositionAsync(int shirtNumber, string newPosition);

    // Delete
    Task DeletePlayerAsync(int shirtNumber);
}
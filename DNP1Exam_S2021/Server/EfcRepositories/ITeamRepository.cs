using Entities;

namespace EfcRepositories;
public interface ITeamRepository
{
    // Create
    Task<Team> CreateTeamAsync(Team team);

    // Read
    Task<List<string>> GetTeamNamesAsync();
    Task<Team?> GetTeamByNameAsync(string teamName);

    // Update
    Task UpdateTeamCoachAsync(string teamName, string newCoachName);

    // Delete
    Task DeleteTeamAsync(string teamName);
}
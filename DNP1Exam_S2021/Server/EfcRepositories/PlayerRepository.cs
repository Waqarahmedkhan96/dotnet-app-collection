using Entities;
using Microsoft.EntityFrameworkCore;

namespace EfcRepositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly FootballDbContext _ctx;

    public PlayerRepository(FootballDbContext ctx)
    {
        _ctx = ctx;
    }

    // Create
    public async Task<Player> CreatePlayerAsync(Player player)
    {
        // Ensure team exists
        if (player.Team != null)
        {
            var team = await _ctx.Teams
                .FirstOrDefaultAsync(t => t.TeamName == player.Team.TeamName);
            if (team == null)
            {
                throw new ArgumentException($"Team with name {player.Team.TeamName} not found.");
            }
            player.Team = team;
        }
        await _ctx.Players.AddAsync(player);
        await _ctx.SaveChangesAsync();
        return player;
    }

    // Read
    public async Task<List<int>> GetShirtNumbersAsync()
    {
        return await _ctx.Players
            .OrderBy(p => p.ShirtNumber)
            .Select(p => p.ShirtNumber)
            .ToListAsync();
    }

    public async Task<Player?> GetByShirtNumberAsync(int ShirtNumber)
    {
        return await _ctx.Players
            .FirstOrDefaultAsync(p => p.ShirtNumber == ShirtNumber);
    }

    public async Task<List<int>> GetByShirtNumberAsync()
    {
        return await _ctx.Players
            .OrderBy(p => p.ShirtNumber)
            .Select(p => p.ShirtNumber)
            .ToListAsync();
    }
    // Update Player
  public async Task UpdatePlayerAsync(int shirtNumber, decimal salary, int goals, Team team)
    {
        var player = await _ctx.Players
            .FirstOrDefaultAsync(p => p.ShirtNumber == shirtNumber);
        if (player == null)
        {
            throw new ArgumentException($"Player with ID {shirtNumber} not found.");
        }
        player.Salary = salary;
        player.GoalsThisSeason = goals;
        player.Team = team;
        await _ctx.SaveChangesAsync();
    }

    // Update
    public async Task UpdatePlayerPositionAsync(int ShirtNumber, string newPosition)
    {
        var player = await _ctx.Players
            .FirstOrDefaultAsync(p => p.ShirtNumber == ShirtNumber);
        if (player == null)
        {
            throw new ArgumentException($"Player with ID {ShirtNumber} not found.");
        }
        player.Position = newPosition;
        await _ctx.SaveChangesAsync();
    }

    // Delete
    public async Task DeletePlayerAsync(int ShirtNumber)
    {
        var player = await _ctx.Players
            .FirstOrDefaultAsync(p => p.ShirtNumber == ShirtNumber);
        if (player == null)
        {
            throw new ArgumentException($"Player with ID {ShirtNumber} not found.");
        }
        _ctx.Players.Remove(player);
        await _ctx.SaveChangesAsync();
    }
}
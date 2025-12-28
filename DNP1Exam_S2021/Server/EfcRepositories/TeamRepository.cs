using Entities;
using Microsoft.EntityFrameworkCore;

namespace EfcRepositories;

public class TeamRepository : ITeamRepository
{
    private readonly FootballDbContext _ctx;

    public TeamRepository(FootballDbContext ctx)
    {
        _ctx = ctx;
    }

    // Create
    public async Task<Team> CreateTeamAsync(Team team)
    {
        await _ctx.Teams.AddAsync(team);
        await _ctx.SaveChangesAsync();
        return team;
    }

    // Read
    public async Task<List<string>> GetTeamNamesAsync()
    {
        return await _ctx.Teams
            .OrderBy(t => t.TeamName)
            .Select(t => t.TeamName)
            .ToListAsync();
    }

    public async Task<Team?> GetTeamByNameAsync(string teamName)
    {
        return await _ctx.Teams
            .FirstOrDefaultAsync(t => t.TeamName == teamName);
    }
    // Update
    public async Task UpdateTeamCoachAsync(string teamName, string newCoachName)
    {
        var team = await _ctx.Teams
            .FirstOrDefaultAsync(t => t.TeamName == teamName);
        if (team == null)
        {
            throw new ArgumentException($"Team with name {teamName} not found.");
        }
        team.NameOfCoach = newCoachName;
        await _ctx.SaveChangesAsync();
    }
    // Delete
    public async Task DeleteTeamAsync(string teamName)
    {
        var team = await _ctx.Teams
            .FirstOrDefaultAsync(t => t.TeamName == teamName);
        if (team == null)
        {
            throw new ArgumentException($"Team with name {teamName} not found.");
        }
        _ctx.Teams.Remove(team);
        await _ctx.SaveChangesAsync();
    }
}
using ApiContracts;
using EfcRepositories;
using Microsoft.AspNetCore.Mvc;
using WebApi.Mappers;

namespace WebApi.Controllers;

[ApiController]
[Route("teams")]
public class TeamsController : ControllerBase
{
    private readonly ITeamRepository _teamRepo;

    public TeamsController(ITeamRepository teamRepo)
    {
        _teamRepo = teamRepo;
    }

    // GET: read teams
    [HttpGet]
    public async Task<ActionResult<List<TeamDto>>> GetAllTeams()
    {
        var teams = await _teamRepo.GetTeamNamesAsync();
        return Ok(teams);
    }

    // GET: read one team
    [HttpGet("{teamName}")]
    public async Task<ActionResult<TeamDto>> GetTeam(string teamName)
    {
        var team = await _teamRepo.GetTeamByNameAsync(teamName);
        if (team == null) return NotFound();

        return Ok(TeamMapper.ToDto(team));
    }

    // POST: create team
    [HttpPost]
    public async Task<ActionResult<TeamDto>> CreateTeam(CreateTeamDto dto)
    {
        var team = TeamMapper.FromCreateDto(dto);
        await _teamRepo.CreateTeamAsync(team);

        return CreatedAtAction(nameof(GetTeam),
            new { teamName = team.TeamName },
            TeamMapper.ToDto(team));
    }

    // PUT: update team
    [HttpPut("{teamName}")]
    public async Task<IActionResult> UpdateTeam(string teamName, UpdateTeamDto dto)
    {
        await _teamRepo.UpdateTeamCoachAsync(teamName, dto.NameOfCoach!);
        return NoContent();
    }

    // DELETE: delete team
    [HttpDelete("{teamName}")]
    public async Task<IActionResult> DeleteTeam(string teamName)
    {
        await _teamRepo.DeleteTeamAsync(teamName);
        return NoContent();
    }
}

using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EfcRepositories;
using WebApi.Mappers;

namespace WebApi.RestControllers;

[ApiController]
[Route("players")]
public class PlayerController : ControllerBase
{
    private readonly IPlayerRepository _playerRepo;
    private readonly ITeamRepository _teamRepo;

    public PlayerController(IPlayerRepository playerRepo, ITeamRepository teamRepo)
    {
        _playerRepo = playerRepo;
        _teamRepo = teamRepo;
    }

    // GET: read players
    [HttpGet]
    public async Task<ActionResult<List<PlayerDto>>> GetAllPlayers()
    {
        var players = await _playerRepo.GetByShirtNumberAsync();
        return Ok(players);
    }

    // GET: read one player
    [HttpGet("{shirtNumber:int}")]
    public async Task<ActionResult<PlayerDto>> GetPlayer(int shirtNumber)
    {
        var player = await _playerRepo.GetByShirtNumberAsync(shirtNumber);
        if (player == null) return NotFound();

        return Ok(PlayerMapper.ToDto(player));
    }
    // POST: create player
    [HttpPost]
    public async Task<ActionResult<PlayerDto>> CreatePlayer(CreatePlayerDto dto)
    {
        var team = await _teamRepo.GetTeamByNameAsync(dto.TeamName!);
        if (team == null) return BadRequest("Team not found");

        var player = PlayerMapper.FromCreateDto(dto, team);
        await _playerRepo.CreatePlayerAsync(player);

        return CreatedAtAction(nameof(GetPlayer),
            new { shirtNumber = player.ShirtNumber },
            PlayerMapper.ToDto(player));
    }

    // PUT: update player
    [HttpPut("{shirtNumber:int}")]
    public async Task<IActionResult> UpdatePlayer(int shirtNumber, UpdatePlayerDto dto)
    {
        var team = await _teamRepo.GetTeamByNameAsync(dto.TeamName!);
        if (team == null) return BadRequest("Team not found");

        await _playerRepo.UpdatePlayerAsync(shirtNumber, dto.Salary, dto.GoalsThisSeason, team);
        return NoContent();
    }
}


using ApiContracts;
using EfcRepositories;
using Microsoft.AspNetCore.Mvc;
using WebApi.Mappers;

namespace WebApi.RestControllers;

[ApiController]
[Route("[controller]")]
public class ToyController : ControllerBase
{
    private readonly KinderGartenRepository _repo;

    public ToyController(KinderGartenRepository repo)
    {
        _repo = repo;
    }

    // Create toy for child
    // Required: POST /Toy/owner/{childId}
    [HttpPost("owner/{childId:int}")]
    public async Task<ActionResult<ToyDto>> Create(int childId, [FromBody] CreateToyDto dto)
    {
        // Route wins
        dto.ChildId = childId;

        var toy = dto.ToEntity();

        // Your repo method returns void, but SaveChanges() sets Id on toy
        await _repo.AddToyToChildAsync(childId, toy);

        return Ok(toy.ToDto());
    }
}

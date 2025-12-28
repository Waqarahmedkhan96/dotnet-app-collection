using ApiContracts;
using EfcRepositories;
using Microsoft.AspNetCore.Mvc;
using WebApi.Mappers;

namespace WebApi.RestControllers;

[ApiController]
[Route("[controller]")]
public class ChildController : ControllerBase
{
    private readonly KinderGartenRepository _repo;

    public ChildController(KinderGartenRepository repo)
    {
        _repo = repo;
    }

    // Create child
    [HttpPost]
    public async Task<ActionResult<ChildDto>> Create([FromBody] CreateChildDto dto)
    {
        var child = dto.ToEntity();
        var created = await _repo.AddChildAsync(child);
        return Ok(created.ToDto());
    }

    // Child IDs
    [HttpGet("ids")]
    public async Task<ActionResult<List<int>>> GetIds()
    {
        var ids = await _repo.GetChildIdsAsync();
        return Ok(ids);
    }

    // Overview list
    // Filters: gender + isFavorite (both can be used together)
    [HttpGet("with-toys")]
    public async Task<ActionResult<List<ChildWithToysDto>>> GetWithToys(
        [FromQuery] GenderDto? gender,
        [FromQuery] bool? isFavorite)
    {
        var children = await _repo.GetChildrenWithToysAsync();

        // Gender filter
        if (gender != null)
        {
            children = children
                .Where(c => (GenderDto)c.Gender == gender.Value)
                .ToList();
        }

        // Map + toy filter
        var result = children.Select(c =>
        {
            var dto = c.ToChildWithToysDto();

            // Favourite filter on toys
            if (isFavorite != null)
            {
                dto.Toys = dto.Toys
                    .Where(t => t.IsFavorite == isFavorite.Value)
                    .ToArray();
            }

            return dto;
        }).ToList();

        // Optional: hide children that ended up with 0 toys after filter
        result = result.Where(r => r.Toys.Length > 0).ToList();

        return Ok(result);
    }

    // Delete toy
    // Required: /Child/Toys/{toyId}
    [HttpDelete("Toys/{toyId:int}")]
    public async Task<IActionResult> DeleteToy(int toyId)
    {
        await _repo.DeleteToyAsync(toyId);
        return NoContent();
    }
}

using ApiContracts;
using Entities;

namespace WebApi.Mappers;

public static class ToyMapper
{
    // Create mapping
    public static Toy ToEntity(this CreateToyDto dto)
    {
        return new Toy
        {
            Name = dto.Name,
            IsFavorite = dto.IsFavorite,
            ChildId = dto.ChildId
        };
    }

    // Read mapping
    public static ToyDto ToDto(this Toy entity)
    {
        return new ToyDto
        {
            Id = entity.Id,
            Name = entity.Name,
            IsFavorite = entity.IsFavorite,
            ChildId = entity.ChildId
        };
    }

    // Update mapping
    public static void UpdateEntity(this Toy entity, UpdateToyDto dto)
    {
        entity.Name = dto.Name;
        entity.IsFavorite = dto.IsFavorite;
        entity.ChildId = dto.ChildId;
    }
}

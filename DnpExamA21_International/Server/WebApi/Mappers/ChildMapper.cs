using ApiContracts;
using Entities;

namespace WebApi.Mappers;

public static class ChildMapper
{
    // Create mapping
    public static Child ToEntity(this CreateChildDto dto)
    {
        return new Child
        {
            Name = dto.Name,
            Age = dto.Age,
            Gender = (Gender)dto.Gender
        };
    }

    // Read mapping
    public static ChildDto ToDto(this Child entity)
    {
        return new ChildDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Age = entity.Age,
            Gender = (GenderDto)entity.Gender
        };
    }

    // Update mapping
    public static void UpdateEntity(this Child entity, UpdateChildDto dto)
    {
        entity.Name = dto.Name;
        entity.Age = dto.Age;
        entity.Gender = (Gender)dto.Gender;
    }

    // Overview mapping
    public static ChildWithToysDto ToChildWithToysDto(this Child entity)
    {
        return new ChildWithToysDto
        {
            ChildId = entity.Id,
            ChildName = entity.Name,
            Toys = entity.Toys.Select(t => t.ToDto()).ToArray()
        };
    }
}

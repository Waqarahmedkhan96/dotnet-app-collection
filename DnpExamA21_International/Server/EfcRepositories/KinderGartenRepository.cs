using Entities;

using Microsoft.EntityFrameworkCore;
namespace EfcRepositories;

public class KinderGartenRepository
{
    private readonly KinderGartenContext _ctx;

    public KinderGartenRepository(KinderGartenContext ctx)
    {
        _ctx = ctx;
    }
    // Create
    public async Task<Child> AddChildAsync(Child child)
    {
        await _ctx.Children.AddAsync(child);
        await _ctx.SaveChangesAsync();
        return child;
    }
    // Read
    public async Task<List<int>> GetChildIdsAsync()
    {
        return await _ctx.Children
            .OrderBy(c => c.Id)
            .Select(c => c.Id)
            .ToListAsync();
    }
    // Add Toy to Child
    public async Task AddToyToChildAsync(int childId, Toy toy)
    {
        var child = await _ctx.Children
            .Include(c => c.Toys)
            .FirstOrDefaultAsync(c => c.Id == childId);
        if (child == null)
        {
            throw new ArgumentException($"Child with Id {childId} not found.");
        }
        child.Toys.Add(toy);
        await _ctx.SaveChangesAsync();
    }

    // Get Child with Toys
    public async Task<Child?> GetChildWithToysAsync(int childId)
    {
        return await _ctx.Children
            .Include(c => c.Toys)
            .FirstOrDefaultAsync(c => c.Id == childId);
    }

    // Read all
public async Task<List<Child>> GetChildrenWithToysAsync()
{
    return await _ctx.Children
        .Include(c => c.Toys)
        .OrderBy(c => c.Id)
        .ToListAsync();
}

// Delete toy
public async Task DeleteToyAsync(int toyId)
{
    var toy = await _ctx.Toys.FindAsync(toyId);
    if (toy != null)
    {
        _ctx.Toys.Remove(toy);
        await _ctx.SaveChangesAsync();
    }
}


    // Delete
    public async Task DeleteChildAsync(int childId)
    {
        var child = await _ctx.Children.FindAsync(childId);
        if (child != null)
        {
            _ctx.Children.Remove(child);
            await _ctx.SaveChangesAsync();
        }
    }

}
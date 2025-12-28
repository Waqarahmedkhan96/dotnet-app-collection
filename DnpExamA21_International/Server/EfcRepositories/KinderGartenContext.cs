using Entities;
using Microsoft.EntityFrameworkCore;

namespace EfcRepositories;

public class KinderGartenContext : DbContext
{
    public DbSet<Child> Children => Set<Child>();
    public DbSet<Toy> Toys => Set<Toy>();
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Absolute Path to one Shared DB File must be updated per your local setup
        const string dbPath = @"C:\Users\waqar\IT-DNP1Y - Source\Exam_Preparation\1. DNP Exam A21 (International)\Server\EfcRepositories\App.db";
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

}

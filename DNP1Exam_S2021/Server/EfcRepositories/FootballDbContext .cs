using Entities;
using Microsoft.EntityFrameworkCore;

namespace EfcRepositories;

public class FootballDbContext : DbContext
{
    public DbSet<Team> Teams { get; set; }
    public DbSet<Player> Players { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Absolute path (update per PC)
        const string dbPath = @"C:\Users\waqar\IT-DNP1Y - Source\Exam_Preparation\2. DNP1 Exam S2021\Server\EfcRepositories\App.db";
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}

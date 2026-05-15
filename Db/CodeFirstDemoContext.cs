using EFCore_CodeFirst.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore_CodeFirst.Db
{
    // Slide 16 - Defining a DbContext
    public class CodeFirstDemoContext : DbContext
    {
        public CodeFirstDemoContext(DbContextOptions<CodeFirstDemoContext> options)
            : base(options) { }

        public DbSet<Player> Players { get; set; }
        public DbSet<PlayerInstrument> PlayerInstruments { get; set; }
        public DbSet<InstrumentType> InstrumentTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Player>()
                .HasMany(p => p.Instruments)
                .WithOne();

            // Slide 17 - Seed data (gọi extension method từ DbSeeder)
            modelBuilder.Seed();
        }
    }
}

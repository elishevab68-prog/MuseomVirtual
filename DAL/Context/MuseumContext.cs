using Microsoft.EntityFrameworkCore;
using MuseumEntities;
namespace DAL.Context
{
    public class MuseumContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Era> Eras { get; set; }
        public DbSet<Creator> Creators { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Artifact> Artifacts { get; set; }
        public DbSet<ConservationReport> ConservationReports { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=MuseumDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = "cat-1", Name = "Paintings and Fine Art", ParentCategoryId = null },
                new Category { Id = "cat-2", Name = "Ancient Sculptures", ParentCategoryId = null }
            );
        }

    }
}

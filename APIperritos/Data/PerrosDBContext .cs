using APIperritos.Models;
using Microsoft.EntityFrameworkCore;

namespace APIperritos.Data
{
    public class PerrosDBContext : DbContext
    {
        public PerrosDBContext(DbContextOptions<PerrosDBContext> options)
            : base(options)
        {
        }

        // Your property in the code is called 'Perritos'
        public DbSet<Perrito> Perritos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // This tells EF Core to look for the table "Perro" 
            // instead of the default "Perritos"
            modelBuilder.Entity<Perrito>().ToTable("Perro");

            // OPTIONAL: If your Primary Key in the DB isn't named "Id", 
            // you can specify it here too:
            // modelBuilder.Entity<Perrito>().HasKey(p => p.Id);
        }
    }
}

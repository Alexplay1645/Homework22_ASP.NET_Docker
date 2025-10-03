using Homework22_ASP.NET_Docker.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Homework22_ASP.NET_Docker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Movie> Movies => Set<Movie>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasKey(m => m.Id);
            base.OnModelCreating(modelBuilder);
        }
    }
}

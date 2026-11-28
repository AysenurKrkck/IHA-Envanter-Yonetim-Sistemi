using IhaEnvanterSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace IhaEnvanterSistemi.Utility
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }
        public DbSet<Drone> Dronelar { get; set; }
        public DbSet<DroneTuru> DroneTurleri { get; set; }
    
    }
}

using Microsoft.EntityFrameworkCore;
using atlas_API.Models;

namespace atlas_API.Data
{
    public class AtlasDbContext : DbContext
    {
        public AtlasDbContext(DbContextOptions<AtlasDbContext> options)
            : base(options)
        {
        }

        public DbSet<VideoLibrary> Videos { get; set; }
    }
}
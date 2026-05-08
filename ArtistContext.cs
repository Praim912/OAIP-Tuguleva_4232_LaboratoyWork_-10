using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace OAIP_Labaratory_10
{
    public class ArtistContext : DbContext
    {
        private static ArtistContext _context = null!;
        private ArtistContext()
        {
            Database.EnsureCreated();
        }

        public static ArtistContext GetContext()
        {
            if (_context == null)
            {
                _context = new ArtistContext();
            }
            return _context;
        }

        public DbSet<Artist> Artists { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseSqlServer(
        "Server=DESKTOP-7RNKHGE;Database=DB_Artists;Trusted_Connection=True;\r\nTrustServerCertificate=True;\r\n");
    }
}

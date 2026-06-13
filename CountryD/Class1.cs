using CountryModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace CountryData
{
    public class CountryContext : DbContext
    {
        public DbSet<Country> Countries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-VNHQ7TP\SQLEXPRESS;Database=CountryDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
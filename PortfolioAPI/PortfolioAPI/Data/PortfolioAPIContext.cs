using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PortfolioAPI.Models;

namespace PortfolioAPI.Data
{
    public class PortfolioAPIContext : DbContext
    {
        public PortfolioAPIContext (DbContextOptions<PortfolioAPIContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=localhost;Initial Catalog=PortfolioDB;Integrated Security=True;Trust Server Certificate=True");
        }

        public DbSet<PortfolioAPI.Models.Project> Project { get; set; } = default!;
    }
}

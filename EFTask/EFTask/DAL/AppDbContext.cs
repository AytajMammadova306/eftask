using EFTask.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.DAL
{
    internal class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("server=localhost;database=AppStore;trusted_connection=true;TrustServerCertificate=true");
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<User>Users { get; set; }
        public DbSet<AppProduct> AppProducts { get; set; }
        public DbSet<Order> Orders { get; set; }
        

    }
}

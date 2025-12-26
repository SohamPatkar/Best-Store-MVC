using Microsoft.EntityFrameworkCore;
using BestStoreMVC.Models;


namespace BestStoreMVC.Services
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions options) : base(options) 
        { 

        }

        public DbSet<Product> Products { get; set; }
    }
}

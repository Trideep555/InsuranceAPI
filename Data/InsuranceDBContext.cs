using InsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InsuranceAPI.Data
{
    public class InsuranceDBContext : DbContext
    {
        public InsuranceDBContext(DbContextOptions<InsuranceDBContext> options) : base(options) { }


        public DbSet<User> User { get; set; }

        public DbSet<Policy> Policy { get; set; }

        public DbSet<Payment> Payment { get; set; }






      
    }
}

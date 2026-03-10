using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace redis.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Department> Departments => Set<Department>();
    }
}

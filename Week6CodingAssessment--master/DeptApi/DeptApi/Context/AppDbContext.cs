using DeptApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DeptApi.Context
{
    public class AppDbContext: DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Dept> Departments { get; set; }
        public DbSet<Manager> Managers { get; set; }

    }
}

using Microsoft.EntityFrameworkCore;
using EdTechAnalytics.Api.Models;

namespace EdTechAnalytics.Api.Data // Make sure this matches your actual project name!
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Mark> Marks { get; set; }
    }
}
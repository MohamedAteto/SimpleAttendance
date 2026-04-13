using Attend.Models;
using Microsoft.EntityFrameworkCore;

namespace Attend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options) { }  

        public DbSet<Student> students { get; set; }
        public DbSet<Subject> subjects { get; set; }
        public DbSet<Attendance> attendances { get; set; }

    }
}

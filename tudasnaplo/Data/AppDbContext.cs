using Microsoft.EntityFrameworkCore;
using tudasnaplo.Models;

namespace tudasnaplo.Data;

public class AppDbContext : DbContext
{
    public DbSet<StudentNote> Notes { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        
        Database.EnsureCreated();
    }
}
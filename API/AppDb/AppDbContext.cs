using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.AppDb;
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }
    
}
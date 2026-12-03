using Microsoft.EntityFrameworkCore;
using AdsBoard.Models;

namespace AdsBoard.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Listing> Listings { get; set; }
}

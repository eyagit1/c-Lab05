using Microsoft.EntityFrameworkCore;
using DashboardData.Models;
namespace DashboardData.Data;
public class AppDbContext : DbContext
{
public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
{
}
// Each DbSet = a SQL Table
public DbSet<SensorData> Sensors { get; set; }
public DbSet<Location> Locations { get; set; } // NEW
public DbSet<Tag> Tags { get; set; } // NEW
public DbSet<SensorValueHistory> SensorValueHistories { get; set; }
}
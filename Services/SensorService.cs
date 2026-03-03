using DashboardData.Models;
using DashboardData.Data; // To access AppDbContext
using Microsoft.EntityFrameworkCore; // Essential for EF Core Async methods

namespace DashboardData.Services;

public class SensorService : ISensorService
{
    private readonly AppDbContext _context;

    // Dependency Injection does the work here:
    // When Blazor creates the SensorService, it automatically passes the DbContext to it.
    public SensorService(AppDbContext context)
    {
        _context = context;
    }

    // ... continuation in the next point

    // Our "database" in memory for now

    public async Task<List<SensorData>> GetSensorsAsync()
    {
        // EF Core translates Include into a SQL JOIN to the Location table
        return await _context.Sensors
            .Include(s => s.Location)
            .ToListAsync();
    }
    // Method to add data (simulated)
    public void AddSensor(SensorData sensor)
    {
        _context.Sensors.Add(sensor);
    }

    public async Task AddSensorAsync(SensorData sensor)
    {
        // 1. Prepare the addition in memory
        _context.Sensors.Add(sensor);

        // 2. Validate the transaction (Generates the SQL INSERT INTO)
        await _context.SaveChangesAsync();
    }
    public async Task<List<SensorData>> GetCriticalSensorsAsync(double threshold)
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .Where(s => s.Value > threshold) // Translated to: WHERE Value > @threshold
            .OrderByDescending(s => s.Value) // Translated to: ORDER BY Value DESC
            .ToListAsync();                  // Triggers SQL execution
    }
    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Sensors.CountAsync();
    }

    public async Task<double> GetAverageValueAsync()
    {
        if (!await _context.Sensors.AnyAsync())
            return 0; // Avoid division by zero
        return await _context.Sensors.AverageAsync(s => s.Value);
    }

    public async Task<double> GetMaxValueAsync()
    {
        return await _context.Sensors.MaxAsync(s => s.Value);
    }
}
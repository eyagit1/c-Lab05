using DashboardData.Models;
using DashboardData.Data; // To access AppDbContext
using Microsoft.EntityFrameworkCore; // Essential for EF Core Async methods

namespace DashboardData.Services;

public class SensorService : ISensorService
{

    private readonly AppDbContext _context;

    public SensorService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<SensorData>> GetSensorsAsync()
    {
        // EF Core translates Include into a SQL JOIN to the Location table
        return await _context.Sensors
            .Include(s => s.Location)
            .ToListAsync();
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
        return await _context.Sensors.AverageAsync(s => s.Value);
    }

    public async Task<double> GetMaxValueAsync()
    {
        return await _context.Sensors.MaxAsync(s => s.Value);
    }

    public async Task<List<Location>> GetLocationsAsync()
    {
        return await _context.Locations.ToListAsync();
    }

    public async Task<SensorData> GetSensorByIdAsync(int id)
    {
        // FindAsync cherche directement par la Clé Primaire (Id)
        return await _context.Sensors.FindAsync(id);
    }

    public async Task AddSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;

        // Historisation de la valeur initiale (TP5)
        sensor.Values.Add(new SensorValueHistory
        {
            MeasuredValue = sensor.Value,
            Date = DateTime.Now
        });

        _context.Sensors.Add(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now; // Mise à jour de la date

        // Ajout à l'historique lors d'une modification (TP5)
        sensor.Values.Add(new SensorValueHistory
        {
            MeasuredValue = sensor.Value,
            Date = DateTime.Now
        });

        _context.Sensors.Update(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSensorAsync(int id)
    {
        var sensor = await _context.Sensors.FindAsync(id);
        if (sensor != null)
        {
            _context.Sensors.Remove(sensor);
            await _context.SaveChangesAsync();
        }
    }

    public void AddSensor(SensorData sensor)
    {
        throw new NotImplementedException();
    }

    public async Task ReloadSensorAsync(SensorData sensor)
    {
        await _context.Entry(sensor).ReloadAsync();
    }

    public async Task<List<LocationStat>> GetAverageValueByLocationAsync()
    {
        // EF Core translates this into: SELECT Location, AVG(Value) FROM Sensors GROUP BY Location
        return await _context.Sensors
            .Include(s => s.Location)
            .GroupBy(s => s.Location.Name)
            .Select(g => new LocationStat
            {
                LocationName = g.Key ?? "Unknown",
                AverageValue = g.Average(s => s.Value)
            })
            .ToListAsync();
    }
    public async Task<List<SensorData>> SearchSensorsAsync(string? locationName, string? searchText, bool showCriticalOnly)
    {
        // AsQueryable() prépare une requête sans l'exécuter
        IQueryable<SensorData> query = _context.Sensors.Include(s => s.Location).AsQueryable();

        // Si un lieu est fourni, on ajoute un WHERE au SQL
        if (!string.IsNullOrEmpty(locationName))
        {
            query = query.Where(s => s.Location.Name == locationName);
        }

        // Si un texte est fourni, on ajoute un autre WHERE (LIKE) au SQL
        if (!string.IsNullOrEmpty(searchText))
        {
            query = query.Where(s => s.Name.Contains(searchText));
        }

        // Apply critical-only filter dynamically
        if (showCriticalOnly)
        {
            query = query.Where(s => s.Value > 30.0);
        }

        // L'exécution SQL (SELECT ...) se fait uniquement ici, avec ToListAsync() !
        return await query.ToListAsync();
    }
}

using DashboardData.Models;
namespace DashboardData.Services;

public interface ISensorService
{
    //before
    //List<SensorData> GetSensors();
    Task<List<SensorData>> GetSensorsAsync();

    void AddSensor(SensorData sensor);
    Task AddSensorAsync(SensorData sensor);
    Task<List<SensorData>> GetCriticalSensorsAsync(double threshold);
    Task<int> GetTotalCountAsync();
    Task<double> GetAverageValueAsync();
    Task<double> GetMaxValueAsync();
    Task ReloadSensorAsync(SensorData sensor);
    Task<List<Location>> GetLocationsAsync();
    Task<SensorData?> GetSensorByIdAsync(int id);
    Task UpdateSensorAsync(SensorData sensor);
    Task DeleteSensorAsync(int id);
    Task<List<LocationStat>> GetAverageValueByLocationAsync();
    Task<List<SensorData>> SearchSensorsAsync(string? locationName, string? searchText, bool showCriticalOnly);
}
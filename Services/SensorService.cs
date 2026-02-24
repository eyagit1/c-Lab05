using DashboardData.Models; // Import namespace where SensorData is located
namespace DashboardData.Services;

public class SensorService : ISensorService

{
    // Our "database" in memory for now
    private List<SensorData> _sensors = new()
{
new SensorData { Name = "Temp_LivingRoom", Value = 22.5 },
new SensorData { Name = "Hum_Kitchen", Value = 45.0 },
new SensorData { Name = "CO2_Office", Value = 800 },
new SensorData { Name = "Temp_Office", Value = 24.0 },
new SensorData { Name = "Temp_Outdoor", Value = 12.0 }
};
    // Method to retrieve data
    public async Task<List<SensorData>> GetSensorsAsync()
    {
        await Task.Delay(2000); // Simulate async data retrieval
        return _sensors;
    }
    // Method to add data (simulated)
    public void AddSensor(SensorData sensor)
    {
        _sensors.Add(sensor);
    }

    public async Task AddSensorAsync(SensorData sensor)
    {
        await Task.Delay(500); // Simulate async add
        _sensors.Add(sensor);
    }
}
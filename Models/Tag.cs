using System.ComponentModel.DataAnnotations;
namespace DashboardData.Models;
public class Tag
{
[Key]
public int Id { get; set; }
[Required] [StringLength(30)]
public string Label { get; set; } // E.g., "Critical", "Maintenance"
// Navigation N-to-N: A tag is on MULTIPLE sensors
public ICollection<SensorData> Sensors { get; set; } = new List<SensorData>();
}
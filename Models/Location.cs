using System.ComponentModel.DataAnnotations;
namespace DashboardData.Models;

public class Location
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Name { get; set; } // E.g., "Server Room"
    public string? Building { get; set; } // E.g., "Building A"
                                          // Navigation: A location contains MULTIPLE sensors
    public ICollection<SensorData> Sensors { get; set; } = new List<SensorData>();
}
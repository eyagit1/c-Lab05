using System.ComponentModel.DataAnnotations;
namespace DashboardData.Models;


public class SensorData
{
        [Key] // Primary Key (PK)
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "The name must be between 3 and 50 characters.")]
        public string Name { get; set; }
        public string Type { get; set; } = "Temperature";
        [Range(-50.0, 150.0)]
        public double Value { get; set; }
        public DateTime LastUpdate { get; set; } = DateTime.Now;
        // ===== RELATIONSHIPS =====
        // FK to Location (1-to-N): each sensor is in ONE location
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid location.")]
        public int LocationId { get; set; }
        public Location Location { get; set; }
        // Navigation N-to-N: a sensor can have MULTIPLE tags
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();

        // 1-to-N: SensorData has many SensorValueHistory
        public ICollection<SensorValueHistory> Values { get; set; } = new List<SensorValueHistory>();


}
public class LocationStat
{
    public string LocationName { get; set; }
    public double AverageValue { get; set; }
}

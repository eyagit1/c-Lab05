using System.ComponentModel.DataAnnotations;
namespace DashboardData.Models;

public class SensorData
{
        [Key] // Primary Key (PK)
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        public string Type { get; set; } = "Temperature";
        public double Value { get; set; }
        public DateTime LastUpdate { get; set; } = DateTime.Now;
        // ===== RELATIONSHIPS =====
        // FK to Location (1-to-N): each sensor is in ONE location
        public int LocationId { get; set; }
        public Location Location { get; set; }
        // Navigation N-to-N: a sensor can have MULTIPLE tags
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();

        // 1-to-N: SensorData has many SensorValueHistory
        public ICollection<SensorValueHistory> ValueHistory { get; set; } = new List<SensorValueHistory>();
}

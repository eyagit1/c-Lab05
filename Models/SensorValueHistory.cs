using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardData.Models
{
    public class SensorValueHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public double MeasuredValue { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [ForeignKey("SensorData")]
        public int SensorDataId { get; set; }
        public SensorData SensorData { get; set; }
    }
}

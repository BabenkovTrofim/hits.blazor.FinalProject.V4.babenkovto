using System.ComponentModel.DataAnnotations;

namespace HealthMonitoringSystem.Data
{
    public class WeightRecord : HealthMetric
    {
        [Range(20, 300, ErrorMessage = "Вес должен быть от 20 до 300 кг")]
        public double Weight { get; set; }
    }
}

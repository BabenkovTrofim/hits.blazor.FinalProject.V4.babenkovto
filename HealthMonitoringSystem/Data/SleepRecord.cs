using System.ComponentModel.DataAnnotations;

namespace HealthMonitoringSystem.Data
{
    public class SleepRecord : HealthMetric
    {
        [Range(0, 24, ErrorMessage = "Сон должен быть от 0 до 24 часов")]
        public double Hours { get; set; } = 8;

        [Range(1, 5, ErrorMessage = "Качество сна оценивается от 1 до 5")]
        public int Quality { get; set; } = 3;

        public string GetStatus()
        {
            if (Hours < 6)
            {
                return "Недосып";
            }
            if (Hours < 7)
            {
                return "Чуть-чуть до нормы";
            }
            if (Hours <= 9)
            {
                return "Норма";
            }
            return "Пересып";
        }

        public string GetStatusCssClass()
        {
            string status = GetStatus();
            if (status == "Недосып")
            {
                return "bg-danger";
            }
            if (status == "Маловато" || status == "Пересып")
            {
                return "bg-warning text-dark";
            }
            return "bg-success";
        }
    }
}

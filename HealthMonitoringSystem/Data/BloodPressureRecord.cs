using System.ComponentModel.DataAnnotations;

namespace HealthMonitoringSystem.Data
{
    public class BloodPressureRecord : HealthMetric
    {
        [Range(60, 250, ErrorMessage = "Верхнее давление должно быть от 60 до 250")]
        public int Systolic { get; set; } = 120;

        [Range(40, 150, ErrorMessage = "Нижнее давление должно быть от 40 до 150")]
        public int Diastolic { get; set; } = 80;

        [Range(30, 220, ErrorMessage = "Пульс должен быть от 30 до 220")]
        public int Pulse { get; set; } = 70;

        public string GetStatus()
        {
            if (Systolic >= 140 || Diastolic >= 90)
            {
                return "Высокое";
            }
            if (Systolic >= 130 || Diastolic >= 85)
            {
                return "Повышенное";
            }
            if (Systolic < 90 || Diastolic < 60)
            {
                return "Пониженное";
            }
            return "Нормальное";
        }

        public string GetStatusCssClass()
        {
            string status = GetStatus();
            if (status == "Высокое")
            {
                return "bg-danger";
            }
            if (status == "Повышенное")
            {
                return "bg-warning text-dark";
            }
            if (status == "Пониженное")
            {
                return "bg-info text-dark";
            }
            return "bg-success";
        }

        public bool IsPulseNormal()
        {
            return Pulse >= 60 && Pulse <= 100;
        }
    }
}

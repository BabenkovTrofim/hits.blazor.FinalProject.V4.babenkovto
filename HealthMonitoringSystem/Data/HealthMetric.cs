using System.ComponentModel.DataAnnotations;

namespace HealthMonitoringSystem.Data
{
    public abstract class HealthMetric
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        [Required(ErrorMessage = "Укажите дату")]
        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(200, ErrorMessage = "Комментарий должен быть не длиннее 200 символов")]
        public string? Note { get; set; }
    }
}

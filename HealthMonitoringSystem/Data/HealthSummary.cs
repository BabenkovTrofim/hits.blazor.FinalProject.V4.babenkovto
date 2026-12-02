namespace HealthMonitoringSystem.Data
{
    public class HealthSummary
    {
        public MetricStatistics Weight { get; set; } = new MetricStatistics();
        public MetricStatistics Systolic { get; set; } = new MetricStatistics();
        public MetricStatistics Diastolic { get; set; } = new MetricStatistics();
        public MetricStatistics Pulse { get; set; } = new MetricStatistics();
        public MetricStatistics SleepHours { get; set; } = new MetricStatistics();
        public MetricStatistics SleepQuality { get; set; } = new MetricStatistics();

        // колво давлений по категориям
        public int PressureNormalCount { get; set; }
        public int PressureElevatedCount { get; set; }
        public int PressureHighCount { get; set; }
        public int PressureLowCount { get; set; }

        // колво пульса за нормой
        public int PulseOutOfRangeCount { get; set; }

        public int ShortSleepCount { get; set; }
        public List<string> Conclusions { get; set; } = new List<string>(); 
    }
}

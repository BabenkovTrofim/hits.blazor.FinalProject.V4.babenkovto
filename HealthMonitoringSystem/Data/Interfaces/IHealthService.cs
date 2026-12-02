namespace HealthMonitoringSystem.Data.Interfaces
{
    public interface IHealthService
    {
        //вес
        Task<List<WeightRecord>> GetWeightRecordsAsync(string userId, DateTime fromDate);
        Task AddWeightRecordAsync(WeightRecord record);
        Task DeleteWeightRecordAsync(int id, string userId);

        //давление/пульс
        Task<List<BloodPressureRecord>> GetPressureRecordsAsync(string userId, DateTime fromDate);
        Task AddPressureRecordAsync(BloodPressureRecord record);
        Task DeletePressureRecordAsync(int id, string userId);

        //сон
        Task<List<SleepRecord>> GetSleepRecordsAsync(string userId, DateTime fromDate);
        Task AddSleepRecordAsync(SleepRecord record);
        Task DeleteSleepRecordAsync(int id, string userId);

        //статистика
        MetricStatistics CalculateStatistics(List<double> values);

        //стат за период
        Task<HealthSummary> GetSummaryAsync(string userId, DateTime fromDate);
    }
}

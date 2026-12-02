using HealthMonitoringSystem.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthMonitoringSystem.Data.Services
{
    public class HealthService : IHealthService
    {
        private readonly ApplicationDbContext _db;

        public HealthService(ApplicationDbContext db)
        {
            _db = db;
        }

        //вес

        public async Task<List<WeightRecord>> GetWeightRecordsAsync(string userId, DateTime fromDate)
        {
            return await _db.WeightRecords
                .Where(r => r.UserId == userId && r.Date >= fromDate)
                .OrderBy(r => r.Date)
                .ToListAsync();
        }

        public async Task AddWeightRecordAsync(WeightRecord record)
        {
            _db.WeightRecords.Add(record);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteWeightRecordAsync(int id, string userId)
        {
            WeightRecord? record = await _db.WeightRecords.FindAsync(id);

            if (record != null && record.UserId == userId)
            {
                _db.WeightRecords.Remove(record);
                await _db.SaveChangesAsync();
            }
        }

        //давл/пульс

        public async Task<List<BloodPressureRecord>> GetPressureRecordsAsync(string userId, DateTime fromDate)
        {
            return await _db.BloodPressureRecords
                .Where(r => r.UserId == userId && r.Date >= fromDate)
                .OrderBy(r => r.Date)
                .ToListAsync();
        }

        public async Task AddPressureRecordAsync(BloodPressureRecord record)
        {
            _db.BloodPressureRecords.Add(record);
            await _db.SaveChangesAsync();
        }

        public async Task DeletePressureRecordAsync(int id, string userId)
        {
            BloodPressureRecord? record = await _db.BloodPressureRecords.FindAsync(id);

            if (record != null && record.UserId == userId)
            {
                _db.BloodPressureRecords.Remove(record);
                await _db.SaveChangesAsync();
            }
        }

        //сон

        public async Task<List<SleepRecord>> GetSleepRecordsAsync(string userId, DateTime fromDate)
        {
            return await _db.SleepRecords
                .Where(r => r.UserId == userId && r.Date >= fromDate)
                .OrderBy(r => r.Date)
                .ToListAsync();
        }

        public async Task AddSleepRecordAsync(SleepRecord record)
        {
            _db.SleepRecords.Add(record);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteSleepRecordAsync(int id, string userId)
        {
            SleepRecord? record = await _db.SleepRecords.FindAsync(id);

            if (record != null && record.UserId == userId)
            {
                _db.SleepRecords.Remove(record);
                await _db.SaveChangesAsync();
            }
        }

        //анализ

        public MetricStatistics CalculateStatistics(List<double> values)
        {
            MetricStatistics stats = new MetricStatistics();

            if (values.Count == 0)
            {
                return stats;
            }

            double sum = 0;
            double min = values[0];
            double max = values[0];

            foreach (double value in values)
            {
                sum = sum + value;
                if (value < min)
                {
                    min = value;
                }
                if (value > max)
                {
                    max = value;
                }
            }

            stats.Count = values.Count;
            stats.Average = Math.Round(sum / values.Count, 1);
            stats.Min = min;
            stats.Max = max;
            stats.First = values[0];
            stats.Last = values[values.Count - 1];

            return stats;
        }

        public async Task<HealthSummary> GetSummaryAsync(string userId, DateTime fromDate)
        {
            HealthSummary summary = new HealthSummary();

            List<WeightRecord> weights = await GetWeightRecordsAsync(userId, fromDate);
            List<BloodPressureRecord> pressures = await GetPressureRecordsAsync(userId, fromDate);
            List<SleepRecord> sleeps = await GetSleepRecordsAsync(userId, fromDate);

            //вес
            List<double> weightValues = new List<double>();
            foreach (WeightRecord record in weights)
            {
                weightValues.Add(record.Weight);
            }
            summary.Weight = CalculateStatistics(weightValues);

            //давл/пульс
            List<double> systolicValues = new List<double>();
            List<double> diastolicValues = new List<double>();
            List<double> pulseValues = new List<double>();

            foreach (BloodPressureRecord record in pressures)
            {
                systolicValues.Add(record.Systolic);
                diastolicValues.Add(record.Diastolic);
                pulseValues.Add(record.Pulse);

                string status = record.GetStatus();
                if (status == "Высокое")
                {
                    summary.PressureHighCount++;
                }
                else if (status == "Повышенное")
                {
                    summary.PressureElevatedCount++;
                }
                else if (status == "Пониженное")
                {
                    summary.PressureLowCount++;
                }
                else
                {
                    summary.PressureNormalCount++;
                }

                if (!record.IsPulseNormal())
                {
                    summary.PulseOutOfRangeCount++;
                }
            }
            summary.Systolic = CalculateStatistics(systolicValues);
            summary.Diastolic = CalculateStatistics(diastolicValues);
            summary.Pulse = CalculateStatistics(pulseValues);

            //сон
            List<double> hoursValues = new List<double>();
            List<double> qualityValues = new List<double>();

            foreach (SleepRecord record in sleeps)
            {
                hoursValues.Add(record.Hours);
                qualityValues.Add(record.Quality);

                if (record.Hours < 7)
                {
                    summary.ShortSleepCount++;
                }
            }
            summary.SleepHours = CalculateStatistics(hoursValues);
            summary.SleepQuality = CalculateStatistics(qualityValues);

            AddConclusions(summary);

            return summary;
        }

        //текстовые выводы
        private void AddConclusions(HealthSummary summary)
        {
            //вес
            if (summary.Weight.Count >= 2)
            {
                double change = Math.Round(summary.Weight.Change, 1);
                if (change > 0)
                {
                    summary.Conclusions.Add("Вес за период вырос на " + change + " кг.");
                }
                else if (change < 0)
                {
                    summary.Conclusions.Add("Вес за период снизился на " + Math.Abs(change) + " кг.");
                }
                else
                {
                    summary.Conclusions.Add("Вес за период не изменился.");
                }
            }

            //давлние
            if (summary.Systolic.HasData)
            {
                BloodPressureRecord average = new BloodPressureRecord();
                average.Systolic = (int)Math.Round(summary.Systolic.Average);
                average.Diastolic = (int)Math.Round(summary.Diastolic.Average);

                summary.Conclusions.Add("Среднее давление " + average.Systolic + "/" + average.Diastolic
                    + " мм рт. ст., категория: " + average.GetStatus().ToLower() + ".");

                if (summary.PressureHighCount > 0)
                {
                    summary.Conclusions.Add("Высокое давление (от 140/90) было зафиксировано "
                        + summary.PressureHighCount + " раз(а). При повторении стоит обратиться к врачу.");
                }
                if (summary.PressureLowCount > 0)
                {
                    summary.Conclusions.Add("Пониженное давление (ниже 90/60) было зафиксировано "
                        + summary.PressureLowCount + " раз(а).");
                }
            }

            //пульс
            if (summary.Pulse.HasData)
            {
                if (summary.PulseOutOfRangeCount > 0)
                {
                    summary.Conclusions.Add("Пульс выходил за пределы нормы 60–100 уд/мин "
                        + summary.PulseOutOfRangeCount + " раз(а).");
                }
                else
                {
                    summary.Conclusions.Add("Пульс всё время был в норме (60–100 уд/мин).");
                }
            }

            //сон
            if (summary.SleepHours.HasData)
            {
                if (summary.SleepHours.Average < 7)
                {
                    summary.Conclusions.Add("В среднем вы спите " + summary.SleepHours.Average
                        + " ч. Это меньше рекомендуемых 7–9 часов.");
                }
                else if (summary.SleepHours.Average > 9)
                {
                    summary.Conclusions.Add("В среднем вы спите " + summary.SleepHours.Average
                        + " ч. Это больше рекомендуемых 7–9 часов.");
                }
                else
                {
                    summary.Conclusions.Add("Средняя продолжительность сна " + summary.SleepHours.Average
                        + " ч. Это в пределах нормы.");
                }

                if (summary.ShortSleepCount > 0)
                {
                    summary.Conclusions.Add("Ночей с недосыпом (меньше 7 часов): " + summary.ShortSleepCount + ".");
                }
            }

            if (summary.Conclusions.Count == 0)
            {
                summary.Conclusions.Add("За выбранный период нет данных. Добавьте измерения, чтобы получить анализ.");
            }
        }
    }
}

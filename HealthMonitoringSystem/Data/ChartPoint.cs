namespace HealthMonitoringSystem.Data
{
    public class ChartPoint
    {
        public string Label { get; set; } = "";    
        public string Tooltip { get; set; } = ""; 
        public double Value { get; set; }       
    }

    public class ChartSeries
    {
        public string Name { get; set; } = "";
        public string Color { get; set; } = "#257de0";
        public List<ChartPoint> Points { get; set; } = new List<ChartPoint>();
    }
}

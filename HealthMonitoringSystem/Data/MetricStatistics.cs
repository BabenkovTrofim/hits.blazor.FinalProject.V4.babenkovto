namespace HealthMonitoringSystem.Data
{
    //1 показатель
    public class MetricStatistics
    {
        public int Count { get; set; }       
        public double Average { get; set; }  
        public double Min { get; set; }     
        public double Max { get; set; }      
        public double First { get; set; }   
        public double Last { get; set; }    

        public double Change
        {
            get { return Last - First; }
        }

        public bool HasData
        {
            get { return Count > 0; }
        }
    }
}

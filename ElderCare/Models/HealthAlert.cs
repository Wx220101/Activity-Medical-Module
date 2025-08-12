public class HealthAlert
{
    public int AlertId { get; set; }
    public int ElderlyId { get; set; }
    public string Metric { get; set; }
    public double Value { get; set; }
    public DateTime AlertTime { get; set; }
}
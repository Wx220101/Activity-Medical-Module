public class ActivityParticipation
{
    public int ParticipationId { get; set; }
    public int ElderlyId { get; set; }
    public int ActivityId { get; set; }
    public string Status { get; set; }
    public DateTime RegistrationTime { get; set; }
    public DateTime? CheckInTime { get; set; }
    public string Feedback { get; set; }
}

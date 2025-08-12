public class VoiceAssistantReminder
{
    public long ReminderId { get; set; }
    public long? OrderId { get; set; }
    public int ElderlyId { get; set; }
    public DateTime ReminderTime { get; set; }
    public int? ReminderCount { get; set; }
    public string ReminderStatus { get; set; } = string.Empty;
}

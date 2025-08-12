public class MedicalOrder
{
    public int OrderId { get; set; }
    public int ElderlyId { get; set; }
    public int StaffId { get; set; }
    public int MedicineId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Dosage { get; set; }
    public string Frequency { get; set; }
    public string Duration { get; set; }
}

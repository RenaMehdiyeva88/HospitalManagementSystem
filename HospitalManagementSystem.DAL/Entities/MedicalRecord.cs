namespace HospitalManagementSystem.DAL.Entities
{
    public class MedicalRecord : BaseEntity
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime RecordDate { get; set; } = DateTime.UtcNow;
        public string Diagnosis { get; set; } = null!;
        public string Treatment { get; set; } = null!;
        public string? Prescription { get; set; }
        public string? LabResults { get; set; }
        public string? Notes { get; set; }
    }
}

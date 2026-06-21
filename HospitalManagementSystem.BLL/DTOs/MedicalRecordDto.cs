namespace HospitalManagementSystem.BLL.DTOs
{
    public class MedicalRecordDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public DateTime RecordDate { get; set; }
        public string Diagnosis { get; set; } = null!;
        public string Treatment { get; set; } = null!;
        public string? Prescription { get; set; }
        public string? LabResults { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; }
    }

    public class CreateMedicalRecordDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; } = null!;
        public string Treatment { get; set; } = null!;
        public string? Prescription { get; set; }
        public string? LabResults { get; set; }
        public string? Notes { get; set; }
    }
    public class UpdateMedicalRecordDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; } = null!;
        public string Treatment { get; set; } = null!;
        public string? Prescription { get; set; }
        public string? LabResults { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = null!;
    }
}

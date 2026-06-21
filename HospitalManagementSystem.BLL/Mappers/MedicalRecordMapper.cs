using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.BLL.Mappers
{
    public static class MedicalRecordMapper
    {
        public static MedicalRecordDto ToDto(MedicalRecord m) => new()
        {
            Id = m.Id,
            PatientId = m.PatientId,
            PatientName = m.Patient != null ? $"{m.Patient.FirstName} {m.Patient.LastName}" : string.Empty,
            DoctorId = m.DoctorId,
            DoctorName = m.Doctor != null ? $"Dr. {m.Doctor.FirstName} {m.Doctor.LastName}" : string.Empty,
            RecordDate = m.RecordDate,
            Diagnosis = m.Diagnosis,
            Treatment = m.Treatment,
            Prescription = m.Prescription,
            LabResults = m.LabResults,
            Notes = m.Notes
        };

        public static MedicalRecord ToEntity(CreateMedicalRecordDto dto) => new()
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            Diagnosis = dto.Diagnosis,
            Treatment = dto.Treatment,
            Prescription = dto.Prescription,
            LabResults = dto.LabResults,
            Notes = dto.Notes
        };

        public static void UpdateEntity(MedicalRecord entity, UpdateMedicalRecordDto dto)
        {
            entity.PatientId = dto.PatientId;
            entity.DoctorId = dto.DoctorId;
            entity.Diagnosis = dto.Diagnosis;
            entity.Treatment = dto.Treatment;
            entity.Prescription = dto.Prescription;
            entity.LabResults = dto.LabResults;
            entity.Notes = dto.Notes;
        }

        public static IEnumerable<MedicalRecordDto> ToDtoList(IEnumerable<MedicalRecord> list)
            => list.Select(ToDto);
    }
}

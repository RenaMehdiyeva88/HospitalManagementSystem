using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.BLL.Mappers
{
    public static class PatientMapper
    {
        public static PatientDto ToDto(Patient patient) => new()
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            Email = patient.Email,
            Phone = patient.Phone,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            Address = patient.Address,
            BloodType = patient.BloodType,
            CreatedAt = patient.CreatedAt
        };

        public static Patient ToEntity(CreatePatientDto dto) => new()
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Phone = dto.Phone.Trim(),
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            Address = dto.Address.Trim(),
            BloodType = dto.BloodType
        };

        public static void UpdateEntity(Patient patient, UpdatePatientDto dto)
        {
            patient.FirstName = dto.FirstName.Trim();
            patient.LastName = dto.LastName.Trim();
            patient.Email = dto.Email.Trim().ToLower();
            patient.Phone = dto.Phone.Trim();
            patient.DateOfBirth = dto.DateOfBirth;
            patient.Gender = dto.Gender;
            patient.Address = dto.Address.Trim();
            patient.BloodType = dto.BloodType;
        }

        public static IEnumerable<PatientDto> ToDtoList(IEnumerable<Patient> patients)
            => patients.Select(ToDto);
    }
}

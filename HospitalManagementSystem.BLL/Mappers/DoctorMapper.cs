using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.BLL.Mappers
{
    public static class DoctorMapper
    {
        public static DoctorDto ToDto(Doctor doctor) => new()
        {
            Id = doctor.Id,
            FirstName = doctor.FirstName,
            LastName = doctor.LastName,
            Email = doctor.Email,
            Phone = doctor.Phone,
            Specialization = doctor.Specialization,
            LicenseNumber = doctor.LicenseNumber,
            DepartmentId = doctor.DepartmentId,
            DepartmentName = doctor.Department?.Name ?? string.Empty,
            CreatedAt = doctor.CreatedAt
        };

        public static Doctor ToEntity(CreateDoctorDto dto) => new()
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Phone = dto.Phone.Trim(),
            Specialization = dto.Specialization.Trim(),
            LicenseNumber = dto.LicenseNumber.Trim(),
            DepartmentId = dto.DepartmentId
        };

        public static void UpdateEntity(Doctor doctor, UpdateDoctorDto dto)
        {
            doctor.FirstName = dto.FirstName.Trim();
            doctor.LastName = dto.LastName.Trim();
            doctor.Email = dto.Email.Trim().ToLower();
            doctor.Phone = dto.Phone.Trim();
            doctor.Specialization = dto.Specialization.Trim();
            doctor.LicenseNumber = dto.LicenseNumber.Trim();
            doctor.DepartmentId = dto.DepartmentId;
        }

        public static IEnumerable<DoctorDto> ToDtoList(IEnumerable<Doctor> doctors)
            => doctors.Select(ToDto);
    }
}

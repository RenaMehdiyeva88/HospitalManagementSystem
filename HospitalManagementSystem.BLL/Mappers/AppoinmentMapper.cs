using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.BLL.Mappers
{
    public static class AppointmentMapper
    {
        public static AppointmentDto ToDto(Appointment appointment) => new()
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            PatientName = appointment.Patient != null
                ? $"{appointment.Patient.FirstName} {appointment.Patient.LastName}"
                : string.Empty,
            DoctorId = appointment.DoctorId,
            DoctorName = appointment.Doctor != null
                ? $"Dr. {appointment.Doctor.FirstName} {appointment.Doctor.LastName}"
                : string.Empty,
            DepartmentName = appointment.Doctor?.Department?.Name ?? string.Empty,
            AppointmentDate = appointment.AppointmentDate,
            AppointmentTime = appointment.AppointmentTime,
            Status = appointment.Status,
            Reason = appointment.Reason,
            Notes = appointment.Notes,
            CreatedAt = appointment.CreatedAt
        };

        public static Appointment ToEntity(CreateAppointmentDto dto) => new()
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            AppointmentDate = dto.AppointmentDate,
            AppointmentTime = dto.AppointmentTime,
            Reason = dto.Reason.Trim(),
            Notes = dto.Notes?.Trim(),
            Status = "Pending"
        };

        public static IEnumerable<AppointmentDto> ToDtoList(IEnumerable<Appointment> appointments)
            => appointments.Select(ToDto);
    }
}

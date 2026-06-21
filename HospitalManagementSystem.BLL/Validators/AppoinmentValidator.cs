using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Validators
{
    public static class AppointmentValidator
    {
        public static Dictionary<string, string[]> Validate(CreateAppointmentDto dto)
        {
            var errors = new Dictionary<string, string[]>();

            if (dto.PatientId <= 0)
                errors["PatientId"] = ["Valid patient is required."];

            if (dto.DoctorId <= 0)
                errors["DoctorId"] = ["Valid doctor is required."];

            if (dto.AppointmentDate.Date < DateTime.Today)
                errors["AppointmentDate"] = ["Appointment date cannot be in the past."];

            if (dto.AppointmentDate.Date > DateTime.Today.AddMonths(6))
                errors["AppointmentDate"] = ["Appointment cannot be scheduled more than 6 months in advance."];

            if (string.IsNullOrWhiteSpace(dto.Reason))
                errors["Reason"] = ["Reason for appointment is required."];

            if (dto.AppointmentTime < TimeSpan.FromHours(8) || dto.AppointmentTime > TimeSpan.FromHours(18))
                errors["AppointmentTime"] = ["Appointment time must be between 08:00 and 18:00."];

            return errors;
        }
    }
}

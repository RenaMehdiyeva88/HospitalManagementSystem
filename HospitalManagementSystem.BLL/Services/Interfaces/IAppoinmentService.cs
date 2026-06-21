using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<AppointmentDto> GetAppointmentByIdAsync(int id);
        Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<AppointmentDto> UpdateAppointmentAsync(UpdateAppointmentDto dto);
        Task DeleteAppointmentAsync(int id);
        Task<AppointmentDto> CancelAppointmentAsync(int id);
        Task<AppointmentDto> ConfirmAppointmentAsync(int id);
        Task<AppointmentDto> CompleteAppointmentAsync(int id);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientAsync(int patientId);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<IEnumerable<AppointmentDto>> GetUpcomingAppointmentsAsync();
    }
}

using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllPatientsAsync();
        Task<PatientDto> GetPatientByIdAsync(int id);
        Task<PatientDto> CreatePatientAsync(CreatePatientDto dto);
        Task<PatientDto> UpdatePatientAsync(UpdatePatientDto dto);
        Task DeletePatientAsync(int id);
        Task<IEnumerable<PatientDto>> SearchPatientsAsync(string searchTerm);
        Task<PatientDto> GetPatientWithAppointmentsAsync(int id);
    }
}

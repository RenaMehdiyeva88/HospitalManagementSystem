using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync();
        Task<DoctorDto> GetDoctorByIdAsync(int id);
        Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto);
        Task<DoctorDto> UpdateDoctorAsync(UpdateDoctorDto dto);
        Task DeleteDoctorAsync(int id);
        Task<IEnumerable<DoctorDto>> GetDoctorsByDepartmentAsync(int departmentId);
        Task<IEnumerable<DoctorDto>> SearchDoctorsAsync(string searchTerm);
    }
}

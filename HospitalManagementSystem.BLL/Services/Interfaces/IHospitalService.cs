using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Services.Interfaces
{
    public interface IHospitalService
    {
        Task<IEnumerable<HospitalDto>> GetAllHospitalsAsync();
        Task<HospitalDto> GetHospitalByIdAsync(int id);
        Task<HospitalDto> CreateHospitalAsync(CreateHospitalDto dto);
        Task<HospitalDto> UpdateHospitalAsync(UpdateHospitalDto dto);
        Task DeleteHospitalAsync(int id);
    }
}

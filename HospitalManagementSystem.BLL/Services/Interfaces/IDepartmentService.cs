using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync();
        Task<DepartmentDto> GetDepartmentByIdAsync(int id);
        Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto);
        Task<DepartmentDto> UpdateDepartmentAsync(UpdateDepartmentDto dto);
        Task DeleteDepartmentAsync(int id);
    }
}

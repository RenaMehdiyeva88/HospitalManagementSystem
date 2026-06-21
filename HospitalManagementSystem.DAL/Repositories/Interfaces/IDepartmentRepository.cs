using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.DAL.Repositories.Interfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<Department?> GetDepartmentWithDoctorsAsync(int departmentId);
        Task<IEnumerable<Department>> GetAllWithDoctorsAsync();
    }
}

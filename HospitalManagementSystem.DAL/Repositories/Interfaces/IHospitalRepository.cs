using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.DAL.Repositories.Interfaces
{
    public interface IHospitalRepository : IGenericRepository<Hospital>
    {
        Task<Hospital?> GetHospitalWithDepartmentsAsync(int hospitalId);
        Task<IEnumerable<Hospital>> SearchHospitalsAsync(string searchTerm);
    }
}

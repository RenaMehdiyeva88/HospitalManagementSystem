using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.DAL.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<Doctor?> GetDoctorWithDepartmentAsync(int doctorId);
        Task<Doctor?> GetDoctorWithAppointmentsAsync(int doctorId);
        Task<IEnumerable<Doctor>> GetDoctorsByDepartmentAsync(int departmentId);
        Task<IEnumerable<Doctor>> SearchDoctorsAsync(string searchTerm);
        Task<Doctor?> GetByEmailAsync(string email);
    }

}

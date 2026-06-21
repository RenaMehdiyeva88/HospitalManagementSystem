using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.DAL.Repositories.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<Patient?> GetPatientWithRecordsAsync(int patientId);
        Task<Patient?> GetPatientWithAppointmentsAsync(int patientId);
        Task<Patient?> GetByEmailAsync(string email);
        Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm);
    }

}

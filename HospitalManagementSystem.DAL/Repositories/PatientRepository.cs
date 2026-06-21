using HospitalManagementSystem.DAL.Data;
using HospitalManagementSystem.DAL.Entities;
using HospitalManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.DAL.Repositories
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(AppDbContext context) : base(context) { }

        public async Task<Patient?> GetPatientWithRecordsAsync(int patientId)
            => await _dbSet
                .Include(p => p.MedicalRecords)
                .FirstOrDefaultAsync(p => p.Id == patientId);

        public async Task<Patient?> GetPatientWithAppointmentsAsync(int patientId)
            => await _dbSet
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .FirstOrDefaultAsync(p => p.Id == patientId);

        public async Task<Patient?> GetByEmailAsync(string email)
            => await _dbSet.FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());

        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();
            return await _dbSet
                .Where(p => p.FirstName.ToLower().Contains(searchTerm)
                         || p.LastName.ToLower().Contains(searchTerm)
                         || p.Email.ToLower().Contains(searchTerm)
                         || p.Phone.Contains(searchTerm))
                .ToListAsync();
        }
    }
}

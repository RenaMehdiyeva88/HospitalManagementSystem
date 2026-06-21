using HospitalManagementSystem.DAL.Data;
using HospitalManagementSystem.DAL.Entities;
using HospitalManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.DAL.Repositories
{
    public class MedicalRecordRepository : GenericRepository<MedicalRecord>, IMedicalRecordRepository
    {
        public MedicalRecordRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<MedicalRecord>> GetAllWithDetailsAsync()
            => await _dbSet
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .ToListAsync();

        public async Task<MedicalRecord?> GetByIdWithDetailsAsync(int id)
            => await _dbSet
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId)
            => await _dbSet
                .Include(m => m.Patient)
                .Where(m => m.PatientId == patientId)
                .ToListAsync();

        public async Task<IEnumerable<MedicalRecord>> GetByDoctorIdAsync(int doctorId)
            => await _dbSet
                .Include(m => m.Doctor)
                .Where(m => m.DoctorId == doctorId)
                .ToListAsync();
    }
}

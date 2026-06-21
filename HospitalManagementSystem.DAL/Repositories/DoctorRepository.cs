using HospitalManagementSystem.DAL.Data;
using HospitalManagementSystem.DAL.Entities;
using HospitalManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.DAL.Repositories
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(AppDbContext context) : base(context) { }

        public async Task<Doctor?> GetDoctorWithDepartmentAsync(int doctorId)
            => await _dbSet
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == doctorId);

        public async Task<Doctor?> GetDoctorWithAppointmentsAsync(int doctorId)
            => await _dbSet
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(d => d.Id == doctorId);

        public async Task<IEnumerable<Doctor>> GetDoctorsByDepartmentAsync(int departmentId)
            => await _dbSet
                .Include(d => d.Department)
                .Where(d => d.DepartmentId == departmentId)
                .ToListAsync();

        public async Task<IEnumerable<Doctor>> SearchDoctorsAsync(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();
            return await _dbSet
                .Include(d => d.Department)
                .Where(d => d.FirstName.ToLower().Contains(searchTerm)
                         || d.LastName.ToLower().Contains(searchTerm)
                         || d.Specialization.ToLower().Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<Doctor?> GetByEmailAsync(string email)
            => await _dbSet.FirstOrDefaultAsync(d => d.Email.ToLower() == email.ToLower());
    }
}

using HospitalManagementSystem.DAL.Data;
using HospitalManagementSystem.DAL.Entities;
using HospitalManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.DAL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context) { }

        public async Task<Department?> GetDepartmentWithDoctorsAsync(int departmentId)
            => await _dbSet
                .Include(d => d.Doctors)
                .FirstOrDefaultAsync(d => d.Id == departmentId);

        public async Task<IEnumerable<Department>> GetAllWithDoctorsAsync()
            => await _dbSet
                .Include(d => d.Doctors)
                .ToListAsync();
    }

}

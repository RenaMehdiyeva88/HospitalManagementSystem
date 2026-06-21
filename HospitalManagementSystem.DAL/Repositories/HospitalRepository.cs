using HospitalManagementSystem.DAL.Data;
using HospitalManagementSystem.DAL.Entities;
using HospitalManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.DAL.Repositories
{
    public class HospitalRepository : GenericRepository<Hospital>, IHospitalRepository
    {
        public HospitalRepository(AppDbContext context) : base(context) { }

        public async Task<Hospital?> GetHospitalWithDepartmentsAsync(int hospitalId)
            => await _dbSet
                .Include(h => h.Departments)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);

        public async Task<IEnumerable<Hospital>> SearchHospitalsAsync(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();

            return await _dbSet
                .Include(h => h.Departments)
                .Where(h => h.Name.ToLower().Contains(searchTerm)
                         || h.Address.ToLower().Contains(searchTerm))
                .ToListAsync();
        }
    }
}

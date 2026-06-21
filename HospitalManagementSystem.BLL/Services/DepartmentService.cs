using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Exceptions;
using HospitalManagementSystem.BLL.Mappers;
using HospitalManagementSystem.BLL.Services.Interfaces;
using HospitalManagementSystem.DAL.Repositories.Interfaces;

namespace HospitalManagementSystem.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetAllWithDoctorsAsync();
            return DepartmentMapper.ToDtoList(departments);
        }

        public async Task<DepartmentDto> GetDepartmentByIdAsync(int id)
        {
            var department = await _departmentRepository.GetDepartmentWithDoctorsAsync(id)
                ?? throw new NotFoundException("Department", id);
            return DepartmentMapper.ToDto(department);
        }

        public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto)
        {
            var department = DepartmentMapper.ToEntity(dto);
            await _departmentRepository.AddAsync(department);
            return DepartmentMapper.ToDto(department);
        }

        public async Task<DepartmentDto> UpdateDepartmentAsync(UpdateDepartmentDto dto)
        {
            var department = await _departmentRepository.GetDepartmentWithDoctorsAsync(dto.Id)
                ?? throw new NotFoundException("Department", dto.Id);

            DepartmentMapper.UpdateEntity(department, dto);
            await _departmentRepository.UpdateAsync(department);
            return DepartmentMapper.ToDto(department);
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            var department = await _departmentRepository.GetDepartmentWithDoctorsAsync(id)
                ?? throw new NotFoundException("Department", id);

            if (department.Doctors.Any(d => !d.IsDeleted))
                throw new BusinessRuleException("Cannot delete department that has active doctors.");

            await _departmentRepository.DeleteAsync(id);
        }
    }
}

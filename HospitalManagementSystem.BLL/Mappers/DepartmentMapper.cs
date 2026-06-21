using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.BLL.Mappers
{
    public static class DepartmentMapper
    {
        public static DepartmentDto ToDto(Department department) => new()
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            Location = department.Location,
            DoctorCount = department.Doctors?.Count(d => !d.IsDeleted) ?? 0
        };

        public static Department ToEntity(CreateDepartmentDto dto) => new()
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Location = dto.Location.Trim()
        };

        public static void UpdateEntity(Department department, UpdateDepartmentDto dto)
        {
            department.Name = dto.Name.Trim();
            department.Description = dto.Description.Trim();
            department.Location = dto.Location.Trim();
        }

        public static IEnumerable<DepartmentDto> ToDtoList(IEnumerable<Department> departments)
            => departments.Select(ToDto);
    }
}

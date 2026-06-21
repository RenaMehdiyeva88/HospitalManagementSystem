using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Exceptions;
using HospitalManagementSystem.BLL.Mappers;
using HospitalManagementSystem.BLL.Services.Interfaces;
using HospitalManagementSystem.DAL.Repositories.Interfaces;

namespace HospitalManagementSystem.BLL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public DoctorService(IDoctorRepository doctorRepository, IDepartmentRepository departmentRepository)
        {
            _doctorRepository = doctorRepository;
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            var doctors = await _doctorRepository.GetAllAsync();
            // Load departments
            var doctorsWithDept = new List<DoctorDto>();
            foreach (var d in doctors)
            {
                var withDept = await _doctorRepository.GetDoctorWithDepartmentAsync(d.Id);
                if (withDept != null) doctorsWithDept.Add(DoctorMapper.ToDto(withDept));
            }
            return doctorsWithDept;
        }

        public async Task<DoctorDto> GetDoctorByIdAsync(int id)
        {
            var doctor = await _doctorRepository.GetDoctorWithDepartmentAsync(id)
                ?? throw new NotFoundException("Doctor", id);
            return DoctorMapper.ToDto(doctor);
        }

        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto)
        {
            if (!await _departmentRepository.ExistsAsync(dto.DepartmentId))
                throw new NotFoundException("Department", dto.DepartmentId);

            var existingEmail = await _doctorRepository.GetByEmailAsync(dto.Email);
            if (existingEmail != null)
                throw new ConflictException($"A doctor with email '{dto.Email}' already exists.");

            var doctor = DoctorMapper.ToEntity(dto);
            await _doctorRepository.AddAsync(doctor);

            var created = await _doctorRepository.GetDoctorWithDepartmentAsync(doctor.Id);
            return DoctorMapper.ToDto(created!);
        }

        public async Task<DoctorDto> UpdateDoctorAsync(UpdateDoctorDto dto)
        {
            var doctor = await _doctorRepository.GetDoctorWithDepartmentAsync(dto.Id)
                ?? throw new NotFoundException("Doctor", dto.Id);

            if (!await _departmentRepository.ExistsAsync(dto.DepartmentId))
                throw new NotFoundException("Department", dto.DepartmentId);

            var existingEmail = await _doctorRepository.GetByEmailAsync(dto.Email);
            if (existingEmail != null && existingEmail.Id != dto.Id)
                throw new ConflictException($"Email '{dto.Email}' is already used by another doctor.");

            DoctorMapper.UpdateEntity(doctor, dto);
            await _doctorRepository.UpdateAsync(doctor);

            var updated = await _doctorRepository.GetDoctorWithDepartmentAsync(doctor.Id);
            return DoctorMapper.ToDto(updated!);
        }

        public async Task DeleteDoctorAsync(int id)
        {
            if (!await _doctorRepository.ExistsAsync(id))
                throw new NotFoundException("Doctor", id);
            await _doctorRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<DoctorDto>> GetDoctorsByDepartmentAsync(int departmentId)
        {
            var doctors = await _doctorRepository.GetDoctorsByDepartmentAsync(departmentId);
            return DoctorMapper.ToDtoList(doctors);
        }

        public async Task<IEnumerable<DoctorDto>> SearchDoctorsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllDoctorsAsync();

            var doctors = await _doctorRepository.SearchDoctorsAsync(searchTerm);
            return DoctorMapper.ToDtoList(doctors);
        }
    }
}

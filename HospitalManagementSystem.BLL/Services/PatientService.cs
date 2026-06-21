using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Exceptions;
using HospitalManagementSystem.BLL.Mappers;
using HospitalManagementSystem.BLL.Services.Interfaces;
using HospitalManagementSystem.BLL.Validators;
using HospitalManagementSystem.DAL.Repositories.Interfaces;

namespace HospitalManagementSystem.BLL.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAllAsync();
            return PatientMapper.ToDtoList(patients);
        }

        public async Task<PatientDto> GetPatientByIdAsync(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Patient", id);
            return PatientMapper.ToDto(patient);
        }

        public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto)
        {
            var errors = PatientValidator.Validate(dto);
            if (errors.Count > 0)
                throw new ValidationException(errors);

            var existing = await _patientRepository.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new ConflictException($"A patient with email '{dto.Email}' already exists.");

            var patient = PatientMapper.ToEntity(dto);
            await _patientRepository.AddAsync(patient);
            return PatientMapper.ToDto(patient);
        }

        public async Task<PatientDto> UpdatePatientAsync(UpdatePatientDto dto)
        {
            var patient = await _patientRepository.GetByIdAsync(dto.Id)
                ?? throw new NotFoundException("Patient", dto.Id);

            var existing = await _patientRepository.GetByEmailAsync(dto.Email);
            if (existing != null && existing.Id != dto.Id)
                throw new ConflictException($"Email '{dto.Email}' is already used by another patient.");

            PatientMapper.UpdateEntity(patient, dto);
            await _patientRepository.UpdateAsync(patient);
            return PatientMapper.ToDto(patient);
        }

        public async Task DeletePatientAsync(int id)
        {
            if (!await _patientRepository.ExistsAsync(id))
                throw new NotFoundException("Patient", id);
            await _patientRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<PatientDto>> SearchPatientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllPatientsAsync();

            var patients = await _patientRepository.SearchPatientsAsync(searchTerm);
            return PatientMapper.ToDtoList(patients);
        }

        public async Task<PatientDto> GetPatientWithAppointmentsAsync(int id)
        {
            var patient = await _patientRepository.GetPatientWithAppointmentsAsync(id)
                ?? throw new NotFoundException("Patient", id);
            return PatientMapper.ToDto(patient);
        }
    }
}

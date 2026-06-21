using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Mappers;
using HospitalManagementSystem.BLL.Services.Interfaces;
using HospitalManagementSystem.DAL.Repositories.Interfaces;

namespace HospitalManagementSystem.BLL.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IMedicalRecordRepository _repo;

        public MedicalRecordService(IMedicalRecordRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetAllMedicalRecordsAsync()
        {
            var data = await _repo.GetAllWithDetailsAsync();
            return MedicalRecordMapper.ToDtoList(data);
        }

        public async Task<MedicalRecordDto> GetMedicalRecordByIdAsync(int id)
        {
            var record = await _repo.GetByIdWithDetailsAsync(id);
            return MedicalRecordMapper.ToDto(record!);
        }

        public async Task<MedicalRecordDto> CreateMedicalRecordAsync(CreateMedicalRecordDto dto)
        {
            var entity = MedicalRecordMapper.ToEntity(dto);
            await _repo.AddAsync(entity);

            return MedicalRecordMapper.ToDto(entity);
        }

        public async Task<MedicalRecordDto> UpdateMedicalRecordAsync(UpdateMedicalRecordDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.Id);

            MedicalRecordMapper.UpdateEntity(entity!, dto);
            await _repo.UpdateAsync(entity!);

            return MedicalRecordMapper.ToDto(entity!);
        }

        public async Task DeleteMedicalRecordAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}

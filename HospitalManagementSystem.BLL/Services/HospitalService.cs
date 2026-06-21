using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Exceptions;
using HospitalManagementSystem.BLL.Mappers;
using HospitalManagementSystem.BLL.Services.Interfaces;
using HospitalManagementSystem.DAL.Repositories.Interfaces;

namespace HospitalManagementSystem.BLL.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _hospitalRepository;

        public HospitalService(IHospitalRepository hospitalRepository)
        {
            _hospitalRepository = hospitalRepository;
        }

        public async Task<IEnumerable<HospitalDto>> GetAllHospitalsAsync()
        {
            var hospitals = await _hospitalRepository.GetAllAsync();
            return HospitalMapper.ToDtoList(hospitals);
        }

        public async Task<HospitalDto> GetHospitalByIdAsync(int id)
        {
            var hospital = await _hospitalRepository.GetHospitalWithDepartmentsAsync(id)
                ?? throw new NotFoundException("Hospital", id);

            return HospitalMapper.ToDto(hospital);
        }

        public async Task<HospitalDto> CreateHospitalAsync(CreateHospitalDto dto)
        {
            var hospital = HospitalMapper.ToEntity(dto);
            await _hospitalRepository.AddAsync(hospital);

            return HospitalMapper.ToDto(hospital);
        }

        public async Task<HospitalDto> UpdateHospitalAsync(UpdateHospitalDto dto)
        {
            var hospital = await _hospitalRepository.GetByIdAsync(dto.Id)
                ?? throw new NotFoundException("Hospital", dto.Id);

            HospitalMapper.UpdateEntity(hospital, dto);
            await _hospitalRepository.UpdateAsync(hospital);

            return HospitalMapper.ToDto(hospital);
        }

        public async Task DeleteHospitalAsync(int id)
        {
            if (!await _hospitalRepository.ExistsAsync(id))
                throw new NotFoundException("Hospital", id);

            await _hospitalRepository.DeleteAsync(id);
        }
    }
}

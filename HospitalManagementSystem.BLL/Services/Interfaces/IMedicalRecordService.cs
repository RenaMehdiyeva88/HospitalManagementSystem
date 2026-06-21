using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Services.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<IEnumerable<MedicalRecordDto>> GetAllMedicalRecordsAsync();
        Task<MedicalRecordDto> GetMedicalRecordByIdAsync(int id);
        Task<MedicalRecordDto> CreateMedicalRecordAsync(CreateMedicalRecordDto dto);
        Task<MedicalRecordDto> UpdateMedicalRecordAsync(UpdateMedicalRecordDto dto);
        Task DeleteMedicalRecordAsync(int id);
    }
}

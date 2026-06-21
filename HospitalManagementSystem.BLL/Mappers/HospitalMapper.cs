using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.DAL.Entities;

namespace HospitalManagementSystem.BLL.Mappers
{
    public static class HospitalMapper
    {
        public static HospitalDto ToDto(Hospital h) => new()
        {
            Id = h.Id,
            Name = h.Name,
            Address = h.Address,
            Phone = h.Phone,
            Email = h.Email 
        };

        public static Hospital ToEntity(CreateHospitalDto dto) => new()
        {
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone,
            Email = dto.Email
        };

        public static void UpdateEntity(Hospital entity, UpdateHospitalDto dto)
        {
            entity.Name = dto.Name;
            entity.Address = dto.Address;
            entity.Phone = dto.Phone;
            entity.Email = dto.Email;
        }

        public static IEnumerable<HospitalDto> ToDtoList(IEnumerable<Hospital> list)
            => list.Select(ToDto);
    }
}

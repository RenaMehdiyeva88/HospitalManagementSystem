using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? departmentId)
        {
            if (departmentId.HasValue)
            {
                var byDept = await _doctorService.GetDoctorsByDepartmentAsync(departmentId.Value);
                return Ok(new { success = true, data = byDept });
            }

            var doctors = string.IsNullOrWhiteSpace(search)
                ? await _doctorService.GetAllDoctorsAsync()
                : await _doctorService.SearchDoctorsAsync(search);
            return Ok(new { success = true, data = doctors });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            return Ok(new { success = true, data = doctor });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto)
        {
            var doctor = await _doctorService.CreateDoctorAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id },
                new { success = true, data = doctor });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDto dto)
        {
            dto.Id = id;
            var doctor = await _doctorService.UpdateDoctorAsync(dto);
            return Ok(new { success = true, data = doctor });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _doctorService.DeleteDoctorAsync(id);
            return Ok(new { success = true, message = "Doctor deleted successfully." });
        }
    }
}

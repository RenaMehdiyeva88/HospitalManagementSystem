using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public MedicalRecordsController(IMedicalRecordService medicalRecordService)
        {
            _medicalRecordService = medicalRecordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = await _medicalRecordService.GetAllMedicalRecordsAsync();
            return Ok(new { success = true, data = records });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _medicalRecordService.GetMedicalRecordByIdAsync(id);
            return Ok(new { success = true, data = record });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMedicalRecordDto dto)
        {
            var record = await _medicalRecordService.CreateMedicalRecordAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = record.Id },
                new { success = true, data = record });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalRecordDto dto)
        {
            dto.Id = id;

            var record = await _medicalRecordService.UpdateMedicalRecordAsync(dto);

            return Ok(new { success = true, data = record });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _medicalRecordService.DeleteMedicalRecordAsync(id);

            return Ok(new
            {
                success = true,
                message = "Medical record deleted successfully."
            });
        }
    }
}

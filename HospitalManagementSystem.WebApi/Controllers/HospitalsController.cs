using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HospitalsController : ControllerBase
    {
        private readonly IHospitalService _hospitalService;

        public HospitalsController(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hospitals = await _hospitalService.GetAllHospitalsAsync();
            return Ok(new { success = true, data = hospitals });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var hospital = await _hospitalService.GetHospitalByIdAsync(id);
            return Ok(new { success = true, data = hospital });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHospitalDto dto)
        {
            var hospital = await _hospitalService.CreateHospitalAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = hospital.Id },
                new { success = true, data = hospital });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHospitalDto dto)
        {
            dto.Id = id;

            var hospital = await _hospitalService.UpdateHospitalAsync(dto);

            return Ok(new { success = true, data = hospital });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _hospitalService.DeleteHospitalAsync(id);

            return Ok(new
            {
                success = true,
                message = "Hospital deleted successfully."
            });
        }
    }
}

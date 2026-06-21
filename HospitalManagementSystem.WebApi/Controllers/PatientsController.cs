using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var patients = string.IsNullOrWhiteSpace(search)
                ? await _patientService.GetAllPatientsAsync()
                : await _patientService.SearchPatientsAsync(search);
            return Ok(new { success = true, data = patients });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            return Ok(new { success = true, data = patient });
        }

        [HttpGet("{id:int}/appointments")]
        public async Task<IActionResult> GetWithAppointments(int id)
        {
            var patient = await _patientService.GetPatientWithAppointmentsAsync(id);
            return Ok(new { success = true, data = patient });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePatientDto dto)
        {
            var patient = await _patientService.CreatePatientAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id },
                new { success = true, data = patient });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientDto dto)
        {
            dto.Id = id;
            var patient = await _patientService.UpdatePatientAsync(dto);
            return Ok(new { success = true, data = patient });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _patientService.DeletePatientAsync(id);
            return Ok(new { success = true, message = "Patient deleted successfully." });
        }
    }
}

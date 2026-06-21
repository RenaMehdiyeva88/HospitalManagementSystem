using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? patientId, [FromQuery] int? doctorId)
        {
            if (patientId.HasValue)
            {
                var byPatient = await _appointmentService.GetAppointmentsByPatientAsync(patientId.Value);
                return Ok(new { success = true, data = byPatient });
            }
            if (doctorId.HasValue)
            {
                var byDoctor = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId.Value);
                return Ok(new { success = true, data = byDoctor });
            }

            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(new { success = true, data = appointments });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            return Ok(new { success = true, data = appointment });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
        {
            var appointment = await _appointmentService.CreateAppointmentAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = appointment.Id },
                new { success = true, data = appointment });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDto dto)
        {
            dto.Id = id;
            var appointment = await _appointmentService.UpdateAppointmentAsync(dto);
            return Ok(new { success = true, data = appointment });
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var appointment = await _appointmentService.CancelAppointmentAsync(id);
            return Ok(new { success = true, data = appointment });
        }

        [HttpPatch("{id:int}/confirm")]
        public async Task<IActionResult> Confirm(int id)
        {
            var appointment = await _appointmentService.ConfirmAppointmentAsync(id);
            return Ok(new { success = true, data = appointment });
        }

        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            var appointment = await _appointmentService.CompleteAppointmentAsync(id);
            return Ok(new { success = true, data = appointment });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _appointmentService.DeleteAppointmentAsync(id);
            return Ok(new { success = true, message = "Appointment deleted successfully." });
        }
    }
}

using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.UI.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(IAppointmentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
            => View(await _service.GetAllAppointmentsAsync());

        public async Task<IActionResult> Details(int id)
            => View(await _service.GetAppointmentByIdAsync(id));

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentDto dto)
        {
            await _service.CreateAppointmentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var a = await _service.GetAppointmentByIdAsync(id);

            var dto = new UpdateAppointmentDto
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                AppointmentTime = a.AppointmentTime,
                Status = a.Status,
                Reason = a.Reason,
                Notes = a.Notes
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateAppointmentDto dto)
        {
            await _service.UpdateAppointmentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var a = await _service.GetAppointmentByIdAsync(id);
            return View(a);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAppointmentAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

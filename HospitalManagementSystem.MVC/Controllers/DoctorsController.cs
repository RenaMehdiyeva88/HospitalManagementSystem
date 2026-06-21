using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.UI.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly IDoctorService _service;

        public DoctorsController(IDoctorService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
            => View(await _service.GetAllDoctorsAsync());

        public async Task<IActionResult> Details(int id)
            => View(await _service.GetDoctorByIdAsync(id));

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorDto dto)
        {
            await _service.CreateDoctorAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var d = await _service.GetDoctorByIdAsync(id);

            return View(new UpdateDoctorDto
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Email = d.Email,
                Specialization = d.Specialization,
                DepartmentId = d.DepartmentId
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateDoctorDto dto)
        {
            await _service.UpdateDoctorAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
            => View(await _service.GetDoctorByIdAsync(id));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteDoctorAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

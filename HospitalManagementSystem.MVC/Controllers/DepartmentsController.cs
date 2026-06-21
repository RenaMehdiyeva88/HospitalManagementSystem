using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.UI.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly IDepartmentService _service;

        public DepartmentsController(IDepartmentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
            => View(await _service.GetAllDepartmentsAsync());

        public async Task<IActionResult> Details(int id)
            => View(await _service.GetDepartmentByIdAsync(id));

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentDto dto)
        {
            await _service.CreateDepartmentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var d = await _service.GetDepartmentByIdAsync(id);

            return View(new UpdateDepartmentDto
            {
                Id = d.Id,
                Name = d.Name
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateDepartmentDto dto)
        {
            await _service.UpdateDepartmentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
            => View(await _service.GetDepartmentByIdAsync(id));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteDepartmentAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

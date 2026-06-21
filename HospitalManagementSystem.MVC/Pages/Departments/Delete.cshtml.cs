using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Departments
{
    public class DeleteModel : PageModel
    {
        private readonly IDepartmentService _departmentService;

        public DeleteModel(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public DepartmentDto Department { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            Department = department;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                await _departmentService.DeleteDepartmentAsync(id);
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}

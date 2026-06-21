using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Departments
{
    public class EditModel : PageModel
    {
        private readonly IDepartmentService _departmentService;

        public EditModel(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [BindProperty]
        public UpdateDepartmentDto Department { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            Department = new UpdateDepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                Location = department.Location
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var updatedDepartment = await _departmentService.UpdateDepartmentAsync(Department);
                return RedirectToPage("Details", new { id = updatedDepartment.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}

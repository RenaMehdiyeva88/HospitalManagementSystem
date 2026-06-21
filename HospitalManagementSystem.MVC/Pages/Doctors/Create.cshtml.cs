using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Doctors
{
    public class CreateModel : PageModel
    {
        private readonly IDoctorService _doctorService;
        private readonly IDepartmentService _departmentService;

        public CreateModel(IDoctorService doctorService, IDepartmentService departmentService)
        {
            _doctorService = doctorService;
            _departmentService = departmentService;
        }

        [BindProperty]
        public CreateDoctorDto Doctor { get; set; } = new();

        public IList<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();

        public async Task OnGetAsync()
        {
            Departments = (await _departmentService.GetAllDepartmentsAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("DepartmentId = " + Doctor.DepartmentId);
            if (!ModelState.IsValid)
            {
                Departments = (await _departmentService.GetAllDepartmentsAsync()).ToList();
                return Page();
            }

            try
            {
                var createdDoctor = await _doctorService.CreateDoctorAsync(Doctor);
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                Departments = (await _departmentService.GetAllDepartmentsAsync()).ToList();
                return Page();
            }
        }
    }
}

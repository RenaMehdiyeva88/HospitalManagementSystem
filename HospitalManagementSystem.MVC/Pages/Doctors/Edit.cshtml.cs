using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Doctors
{
    public class EditModel : PageModel
    {
        private readonly IDoctorService _doctorService;
        private readonly IDepartmentService _departmentService;

        public EditModel(IDoctorService doctorService, IDepartmentService departmentService)
        {
            _doctorService = doctorService;
            _departmentService = departmentService;
        }

        [BindProperty]
        public UpdateDoctorDto Doctor { get; set; } = new();

        public IList<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            Doctor = new UpdateDoctorDto
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                Email = doctor.Email,
                Phone = doctor.Phone,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                DepartmentId = doctor.DepartmentId
            };

            Departments = (await _departmentService.GetAllDepartmentsAsync()).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Departments = (await _departmentService.GetAllDepartmentsAsync()).ToList();
                return Page();
            }

            try
            {
                var updatedDoctor = await _doctorService.UpdateDoctorAsync(Doctor);
                return RedirectToPage("Details", new { id = updatedDoctor.Id });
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

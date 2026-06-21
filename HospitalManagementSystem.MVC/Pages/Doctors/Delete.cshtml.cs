using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Doctors
{
    public class DeleteModel : PageModel
    {
        private readonly IDoctorService _doctorService;

        public DeleteModel(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        public DoctorDto Doctor { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            Doctor = doctor;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                await _doctorService.DeleteDoctorAsync(id);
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

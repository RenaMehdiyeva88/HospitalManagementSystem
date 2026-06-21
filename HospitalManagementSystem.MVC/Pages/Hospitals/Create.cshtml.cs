using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Hospitals
{
    public class CreateModel : PageModel
    {
        private readonly IHospitalService _hospitalService;

        public CreateModel(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }

        [BindProperty]
        public CreateHospitalDto Hospital { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _hospitalService.CreateHospitalAsync(Hospital);
            return RedirectToPage("Index");
        }
    }
}

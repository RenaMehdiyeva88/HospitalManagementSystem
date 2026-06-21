using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Hospitals
{
    public class EditModel : PageModel
    {
        private readonly IHospitalService _hospitalService;

        public EditModel(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }

        [BindProperty]
        public UpdateHospitalDto Hospital { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var h = await _hospitalService.GetHospitalByIdAsync(id);

            Hospital = new UpdateHospitalDto
            {
                Id = h.Id,
                Name = h.Name,
                Address = h.Address,
                Phone = h.Phone,
                Email = h.Email
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _hospitalService.UpdateHospitalAsync(Hospital);
            return RedirectToPage("Index");
        }
    }
}

using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Hospitals
{
    public class DetailsModel : PageModel
    {
        private readonly IHospitalService _hospitalService;

        public DetailsModel(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }

        public HospitalDto Hospital { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Hospital = await _hospitalService.GetHospitalByIdAsync(id);
            return Page();
        }
    }
}

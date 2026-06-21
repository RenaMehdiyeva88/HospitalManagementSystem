using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.MedicalRecords
{
    public class DetailsModel : PageModel
    {
        private readonly IMedicalRecordService _service;

        public DetailsModel(IMedicalRecordService service)
        {
            _service = service;
        }

        public MedicalRecordDto Record { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Record = await _service.GetMedicalRecordByIdAsync(id);
            return Page();
        }
    }
}

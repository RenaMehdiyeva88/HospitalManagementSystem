using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.MedicalRecords
{
    public class EditModel : PageModel
    {
        private readonly IMedicalRecordService _service;

        public EditModel(IMedicalRecordService service)
        {
            _service = service;
        }

        [BindProperty]
        public UpdateMedicalRecordDto Record { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var r = await _service.GetMedicalRecordByIdAsync(id);

            Record = new UpdateMedicalRecordDto
            {
                Id = r.Id,
                PatientId = r.PatientId,
                DoctorId = r.DoctorId,
                Diagnosis = r.Diagnosis,
                Treatment = r.Treatment,
                Status = r.Status,
                Notes = r.Notes
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _service.UpdateMedicalRecordAsync(Record);
            return RedirectToPage("Index");
        }
    }
}

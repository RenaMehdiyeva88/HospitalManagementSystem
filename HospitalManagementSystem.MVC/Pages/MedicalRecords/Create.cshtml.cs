using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagementSystem.UI.Pages.MedicalRecords
{
    public class CreateModel : PageModel
    {
        private readonly IMedicalRecordService _service;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public CreateModel(IMedicalRecordService service, IPatientService patientService, IDoctorService doctorService)
        {
            _service = service;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        [BindProperty]
        public CreateMedicalRecordDto Record { get; set; } = new();

        public IEnumerable<SelectListItem> Patients { get; set; } = [];
        public IEnumerable<SelectListItem> Doctors { get; set; } = [];

        public async Task OnGetAsync()
        {
            await LoadSelectListsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                return Page();
            }

            await _service.CreateMedicalRecordAsync(Record);
            return RedirectToPage("Index");
        }

        private async Task LoadSelectListsAsync()
        {
            var patients = await _patientService.GetAllPatientsAsync();
            Patients = patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.FullName
            });

            var doctors = await _doctorService.GetAllDoctorsAsync();
            Doctors = doctors.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.FullName
            });
        }
    }
}

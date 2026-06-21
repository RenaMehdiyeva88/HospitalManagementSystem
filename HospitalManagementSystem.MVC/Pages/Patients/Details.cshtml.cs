using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Patients
{
    public class DetailsModel : PageModel
    {
        private readonly IPatientService _patientService;

        public DetailsModel(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public PatientDto Patient { get; set; } = new();
        public IList<AppointmentDto> Appointments { get; set; } = new List<AppointmentDto>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            Patient = patient;
            var patientWithAppointments = await _patientService.GetPatientWithAppointmentsAsync(id);
            if (patientWithAppointments != null)
            {
                // Note: This assumes PatientDto has an Appointments property or similar
            }

            return Page();
        }
    }
}

using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Exceptions;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public CreateModel(IAppointmentService appointmentService, IPatientService patientService, IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        [BindProperty]
        public CreateAppointmentDto Appointment { get; set; } = new();

        public IList<PatientDto> Patients { get; set; } = new List<PatientDto>();
        public IList<DoctorDto> Doctors { get; set; } = new List<DoctorDto>();

        public async Task OnGetAsync()
        {
            Patients = (await _patientService.GetAllPatientsAsync()).ToList();
            Doctors = (await _doctorService.GetAllDoctorsAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Patients = (await _patientService.GetAllPatientsAsync()).ToList();
                Doctors = (await _doctorService.GetAllDoctorsAsync()).ToList();
                return Page();
            }

            try
            {
                await _appointmentService.CreateAppointmentAsync(Appointment);
                return RedirectToPage("Index");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                    foreach (var msg in error.Value)
                        ModelState.AddModelError($"Appointment.{error.Key}", msg);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            Patients = (await _patientService.GetAllPatientsAsync()).ToList();
            Doctors = (await _doctorService.GetAllDoctorsAsync()).ToList();
            return Page();
        }
    }
}

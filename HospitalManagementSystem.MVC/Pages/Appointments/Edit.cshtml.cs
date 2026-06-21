using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Appointments
{
    public class EditModel : PageModel
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public EditModel(IAppointmentService appointmentService, IPatientService patientService, IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        [BindProperty]
        public UpdateAppointmentDto Appointment { get; set; } = new();

        public IList<PatientDto> Patients { get; set; } = new List<PatientDto>();
        public IList<DoctorDto> Doctors { get; set; } = new List<DoctorDto>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            Appointment = new UpdateAppointmentDto
            {
                Id = appointment.Id,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime,
                Status = appointment.Status,
                Reason = appointment.Reason,
                Notes = appointment.Notes
            };

            Patients = (await _patientService.GetAllPatientsAsync()).ToList();
            Doctors = (await _doctorService.GetAllDoctorsAsync()).ToList();

            return Page();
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
                var updatedAppointment = await _appointmentService.UpdateAppointmentAsync(Appointment);
                return RedirectToPage("Details", new { id = updatedAppointment.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                Patients = (await _patientService.GetAllPatientsAsync()).ToList();
                Doctors = (await _doctorService.GetAllDoctorsAsync()).ToList();
                return Page();
            }
        }
    }
}

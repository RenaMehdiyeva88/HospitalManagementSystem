using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Appointments
{
    public class IndexModel : PageModel
    {
        private readonly IAppointmentService _appointmentService;

        public IndexModel(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public IList<AppointmentDto> Appointments { get; set; } = new List<AppointmentDto>();

        public async Task OnGetAsync()
        {
            Appointments = (await _appointmentService.GetAllAppointmentsAsync()).ToList();
        }
    }
}

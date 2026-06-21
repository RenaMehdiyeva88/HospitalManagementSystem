using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Patients
{
    public class IndexModel : PageModel
    {
        private readonly IPatientService _patientService;

        public IndexModel(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public IList<PatientDto> Patients { get; set; } = new List<PatientDto>();

        public string SearchTerm { get; set; } = string.Empty;

        public async Task OnGetAsync(string searchTerm = "")
        {
            SearchTerm = searchTerm;
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Patients = (await _patientService.GetAllPatientsAsync()).ToList();
            }
            else
            {
                Patients = (await _patientService.SearchPatientsAsync(searchTerm)).ToList();
            }
        }
    }
}

using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Doctors
{
    public class IndexModel : PageModel
    {
        private readonly IDoctorService _doctorService;

        public IndexModel(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        public IList<DoctorDto> Doctors { get; set; } = new List<DoctorDto>();

        public string SearchTerm { get; set; } = string.Empty;

        public async Task OnGetAsync(string searchTerm = "")
        {
            SearchTerm = searchTerm;
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Doctors = (await _doctorService.GetAllDoctorsAsync()).ToList();
            }
            else
            {
                Doctors = (await _doctorService.SearchDoctorsAsync(searchTerm)).ToList();
            }
        }
    }
}

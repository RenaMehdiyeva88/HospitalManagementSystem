using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.Hospitals
{
    public class IndexModel : PageModel
    {
        private readonly IHospitalService _hospitalService;

        public IndexModel(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }

        public IList<HospitalDto> Hospitals { get; set; } = new List<HospitalDto>();

        public async Task OnGetAsync()
        {
            Hospitals = (await _hospitalService.GetAllHospitalsAsync()).ToList();
        }
    }
}

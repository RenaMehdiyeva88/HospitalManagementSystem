using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.UI.Pages.MedicalRecords
{

    public class IndexModel : PageModel
    {
        private readonly IMedicalRecordService _service;

        public IndexModel(IMedicalRecordService service)
        {
            _service = service;
        }

        public IList<MedicalRecordDto> Records { get; set; } = new List<MedicalRecordDto>();

        public async Task OnGetAsync()
        {
            Records = (await _service.GetAllMedicalRecordsAsync()).ToList();
        }
    }
}

using HospitalManagementSystem.BLL.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.UI.Controllers
{
    public class MedicalRecordsController : Controller
    {
        private readonly HttpClient _http;

        public MedicalRecordsController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        // GET: /MedicalRecords
        public async Task<IActionResult> Index()
        {
            var data = await _http.GetFromJsonAsync<List<MedicalRecordDto>>("api/medicalrecords");
            return View(data);
        }

        // GET: /MedicalRecords/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var data = await _http.GetFromJsonAsync<MedicalRecordDto>($"api/medicalrecords/{id}");
            return View(data);
        }

        // GET: /MedicalRecords/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /MedicalRecords/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateMedicalRecordDto dto)
        {
            await _http.PostAsJsonAsync("api/medicalrecords", dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /MedicalRecords/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var r = await _http.GetFromJsonAsync<MedicalRecordDto>($"api/medicalrecords/{id}");

            var dto = new UpdateMedicalRecordDto
            {
                Id = r.Id,
                PatientId = r.PatientId,
                DoctorId = r.DoctorId,
                Diagnosis = r.Diagnosis,
                Treatment = r.Treatment,
                Prescription = r.Prescription,
                LabResults = r.LabResults,
                Notes = r.Notes
            };

            return View(dto);
        }

        // POST: /MedicalRecords/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateMedicalRecordDto dto)
        {
            await _http.PutAsJsonAsync("api/medicalrecords", dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /MedicalRecords/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _http.GetFromJsonAsync<MedicalRecordDto>($"api/medicalrecords/{id}");
            return View(data);
        }

        // POST: /MedicalRecords/Delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _http.DeleteAsync($"api/medicalrecords/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}

using HospitalManagementSystem.BLL.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.UI.Controllers
{
    public class HospitalsController : Controller
    {
        private readonly HttpClient _http;

        public HospitalsController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        // GET: /Hospitals
        public async Task<IActionResult> Index()
        {
            var data = await _http.GetFromJsonAsync<List<HospitalDto>>("api/hospitals");
            return View(data);
        }

        // GET: /Hospitals/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var data = await _http.GetFromJsonAsync<HospitalDto>($"api/hospitals/{id}");
            return View(data);
        }

        // GET: /Hospitals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Hospitals/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateHospitalDto dto)
        {
            await _http.PostAsJsonAsync("api/hospitals", dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Hospitals/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _http.GetFromJsonAsync<HospitalDto>($"api/hospitals/{id}");

            var dto = new UpdateHospitalDto
            {
                Id = data.Id,
                Name = data.Name,
                Address = data.Address,
                Phone = data.Phone,
                Email = data.Email
            };

            return View(dto);
        }

        // POST: /Hospitals/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateHospitalDto dto)
        {
            await _http.PutAsJsonAsync("api/hospitals", dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Hospitals/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _http.GetFromJsonAsync<HospitalDto>($"api/hospitals/{id}");
            return View(data);
        }

        // POST: /Hospitals/Delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _http.DeleteAsync($"api/hospitals/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}

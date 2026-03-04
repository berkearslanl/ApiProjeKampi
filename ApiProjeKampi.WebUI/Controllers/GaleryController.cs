using ApiProjeKampi.WebUI.Dtos.GaleryDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class GaleryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public GaleryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> GaleryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7087/api/Galeries");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultGaleryDto>>(json);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateGalery(CreateGaleryDto createGaleryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createGaleryDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7087/api/Galeries", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GaleryList");
            }
            return RedirectToAction("GaleryList");
        }

        [HttpGet]
        public async Task<IActionResult> GetGaleryById(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7087/api/Galeries/GetGalery?id=" + id);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetGaleryByIdDto>(json);
                return Json(value);
            }
            return Json(null);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGalery(UpdateGaleryDto updateGaleryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateGaleryDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7087/api/Galeries", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GaleryList");
            }
            return RedirectToAction("GaleryList");
        }

        public async Task<IActionResult> DeleteGalery(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync("https://localhost:7087/api/Galeries?id=" + id);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GaleryList");
            }
            return RedirectToAction("GaleryList");
        }
    }
}

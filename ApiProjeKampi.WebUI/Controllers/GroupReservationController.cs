using ApiProjeKampi.WebUI.Dtos.GroupReservationDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class GroupReservationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public GroupReservationController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> GroupReservationList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7087/api/GroupReservations");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultGroupReservationDto>>(json);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateGroupReservation()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateGroupReservation(CreateGroupReservationDto createGroupReservationDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createGroupReservationDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7087/api/GroupReservations", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GroupReservationList");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateGroupReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7087/api/GroupReservations/GetGroupReservation?id=" + id);
            var json = await response.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetGroupReservationByIdDto>(json);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateGroupReservation(UpdateGroupReservationDto updateGroupReservationDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateGroupReservationDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7087/api/GroupReservations", stringContent);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GroupReservationList");
            }
            return View(updateGroupReservationDto);
        }
        public async Task<IActionResult> DeleteGroupReservation(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync("https://localhost:7087/api/GroupReservations?id=" + id);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GroupReservationList");
            }
            return View();
        }
    }
}

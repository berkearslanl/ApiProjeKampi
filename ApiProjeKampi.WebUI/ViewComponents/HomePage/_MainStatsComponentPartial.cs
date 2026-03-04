using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.ViewComponents.HomePage
{
    public class _MainStatsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _MainStatsComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7087/api/Statistics/ProductCount");
            var json = await response.Content.ReadAsStringAsync();
            ViewBag.v1 = json;

            var client2 = _httpClientFactory.CreateClient();
            var response2 = await client2.GetAsync("https://localhost:7087/api/Statistics/ChefCount");
            var json2 = await response2.Content.ReadAsStringAsync();
            ViewBag.v2 = json2;

            var client3 = _httpClientFactory.CreateClient();
            var response3 = await client3.GetAsync("https://localhost:7087/api/Statistics/ReservationCount");
            var json3 = await response3.Content.ReadAsStringAsync();
            ViewBag.v3 = json3;

            var client4 = _httpClientFactory.CreateClient();
            var response4 = await client4.GetAsync("https://localhost:7087/api/Statistics/TotalGuestCount");
            var json4 = await response4.Content.ReadAsStringAsync();
            ViewBag.v4 = json4;


            return View();
        }
    }
}

using ApiProjeKampi.WebUI.Dtos.MessagesDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.ViewComponents.AdminLayout
{
    public class _AdminLayoutNavbarMessageListComponentPartial:ViewComponent
    {
        private  readonly IHttpClientFactory _httpClientFactory;

        public _AdminLayoutNavbarMessageListComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7087/api/Messages/MessageListByIsReadFalse");
            if(response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMessageDto>>(json);
                return View(values);
            }
            return View();
        }
    }
}

using ApiProjeKampi.WebUI.Dtos.ProductDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiProjeKampi.WebUI.ViewComponents.DefaultMenuViewComponents
{
    public class _DefaultMenuProductComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultMenuProductComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(int categoryId = 0)
        {
            var client = _httpClientFactory.CreateClient();

            HttpResponseMessage responseMessage;

            if (categoryId == 0)
            {
                responseMessage = await client.GetAsync("https://localhost:7057/api/Products");
            }
            else
            {
                responseMessage = await client.GetAsync($"https://localhost:7057/api/Products/GetProductsByCategory?categoryId={categoryId}");
            }

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData);
                return View(values);
            }

            return View();
        }
    }
}
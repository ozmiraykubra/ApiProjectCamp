using ApiProjeKampi.WebUI.Dtos.ChefDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class ChefController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ChefController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> ChefList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7057/api/Chefs");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultChefDto>>(jsonData);
                return View(values);
            }

            return View(new List<ResultChefDto>());
        }

        /*
                public async Task<IActionResult> ChefsList()
                {
                    var client = _httpClientFactory.CreateClient();
                    var responseMessage = await client.GetAsync("https://localhost:7057/api/Chefs");

                    return Content(responseMessage.StatusCode.ToString());
                }

        */
        /*       public async Task<IActionResult> ChefsList()
               {
                   var client = _httpClientFactory.CreateClient();
                   var responseMessage = await client.GetAsync("https://localhost:7057/api/Chefs");

                   if (responseMessage.IsSuccessStatusCode)
                   {
                       var jsonData = await responseMessage.Content.ReadAsStringAsync();
                       var values = JsonConvert.DeserializeObject<List<ResultChefsDto>>(jsonData);

                       // Düzenlenen Kısım: Content kelimelerini sildik, view şablonuna verileri bastık!
                       return View(values);
                   }

                   return View();
               }

       */
        /*
                   public async Task<IActionResult> ChefsList()
                   {
                       var client = _httpClientFactory.CreateClient();
                       var responseMessage = await client.GetAsync("https://localhost:7057/api/Chefs");

                       if (responseMessage.IsSuccessStatusCode)
                       {
                           var jsonData = await responseMessage.Content.ReadAsStringAsync();

                           var values = JsonConvert.DeserializeObject<List<ResultChefsDto>>(jsonData);

                           if (values == null)
                           {
                               return Content("values NULL");
                           }

                           return Content("Kayıt Sayısı = " + values.Count);
                       }

                       return Content("API başarısız");
                   }
         */
        [HttpGet]
        public IActionResult CreateChef()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateChef(CreateChefDto createChefDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createChefDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7057/api/Chefs", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ChefList");
            }
            return View();
        }

        public async Task<IActionResult> DeleteChef(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7057/api/Chefs?id=" + id);
            return RedirectToAction("ChefList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateChef(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7057/api/Chefs/GetChef?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetChefByIdDto>(jsonData);
            return View(value);
        }



        /*      [HttpGet]
              public async Task<IActionResult> UpdateChefs(int id)
              {
                  var client = _httpClientFactory.CreateClient();
                  var responseMessage = await client.GetAsync("https://localhost:7057/api/Chefss/GetChefs?id=" + id);
                  var jsonData = await responseMessage.Content.ReadAsStringAsync();
                  var value = JsonConvert.DeserializeObject<GetChefsByIdDto>(jsonData);
                  return View(value);
              }
      */



        [HttpPost]
        public async Task<IActionResult> UpdateChef(GetChefByIdDto updateChefDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateChefDto);
            StringContent stringContent =
                new StringContent(jsonData, Encoding.UTF8, "application/json");

            var responseMessage =
                await client.PutAsync("https://localhost:7057/api/Chefs", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ChefList");
            }

            return View(updateChefDto);
        }



  /*      [HttpPost]
        public async Task<IActionResult> UpdateChefs(GetChefByIdDto updateChefsDto) // Burayı GetChefsByIdDto yaptık
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateChefsDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API linkinin sonundaki "/" işaretini de kaldırdık
            var responseMessage = await client.PutAsync("https://localhost:7057/api/Chefs", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("ChefList");
            }

            return View(updateChefsDto);
        }

*/

        /*     [HttpPost]
             public async Task<IActionResult> UpdateChefs(UpdateChefsDto updateChefsDto)
             {
                 var client = _httpClientFactory.CreateClient();
                 var jsonData = JsonConvert.SerializeObject(updateChefsDto);
                 StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                 await client.PutAsync("https://localhost:7057/api/Chefss/", stringContent);
                 return RedirectToAction("ChefsList");
             }


         */
    }
}

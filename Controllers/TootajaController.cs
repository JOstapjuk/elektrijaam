using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TootajaController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public TootajaController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetTootajad([FromQuery] int page = 1)
        {
            var url = $"https://reqres.in/api/users?page={page}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }

            var content = await response.Content.ReadAsStringAsync();
            return Content(content, "application/json");
        }
    }
}

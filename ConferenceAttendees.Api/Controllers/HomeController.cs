using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceAttendees.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController(IConfiguration configuration) : ControllerBase
    {
        private readonly IConfiguration _configuration = configuration;

        [HttpGet]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<ActionResult<string>> Get()
        {
            var configValue = _configuration["Environment"];
            var aspnetValue = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            var output = $"Configuration Value: {configValue}, ASPNETCORE_ENVIRONMENT: {aspnetValue}";

            return Ok(output);
        }
    }
}

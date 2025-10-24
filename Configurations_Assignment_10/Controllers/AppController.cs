using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Configurations_Assignment_10.Models;
using Microsoft.Extensions.Options;
namespace Configurations_Assignment_10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _settings;

        public AppController(IConfiguration configuration,IOptions< MySettings> settings )
        {
            _configuration = configuration;
            _settings = settings.Value;
        }

        [HttpGet]
        public ActionResult GetConfigAppSetting()
        {
            var manuel = new {
                AppName = _configuration["MySettings:ApplicationName"],
                Version = _configuration["MySettings:Version"],
                MaxItems = int.Parse(_configuration["MySettings:MaxItems"] ?? "0")
            };


            var options = _settings;

            return Ok(new
            {
                ManuelReading = manuel,
                UsingOptions = options
            });

        }
    }
}

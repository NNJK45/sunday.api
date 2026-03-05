using Microsoft.AspNetCore.Mvc;
using SUNDAY.SECURITY.Validation;
using SUNDAY.TOOLS.FileConverter.Interfaces;

namespace SUNDAY.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private IFileConverterServices _fileConverterServices;

        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(IFileConverterServices fileConverterServices, ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
            _fileConverterServices = fileConverterServices;
        }



        [HttpGet(Name = "GetWeatherForecast")]
        [APIKEYValidation]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }


    }
}

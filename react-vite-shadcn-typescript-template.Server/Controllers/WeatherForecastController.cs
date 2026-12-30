using Microsoft.AspNetCore.Mvc;
using react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.Contracts;
using react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.DTOs;

namespace react_vite_shadcn_typescript_template.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherForecastService _weatherForecastService;

        public WeatherForecastController(IWeatherForecastService weatherForecastService)
        {
            _weatherForecastService = weatherForecastService;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return _weatherForecastService.GetForecasts();
        }
    }
}

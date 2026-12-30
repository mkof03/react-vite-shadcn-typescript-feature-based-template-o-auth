using react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.Contracts;
using Forecast = react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.DTOs.WeatherForecast;

namespace react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.Services
{
    public sealed class WeatherForecastService : IWeatherForecastService
    {
        private static readonly string[] Summaries =
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        public IEnumerable<Forecast> GetForecasts()
        {
            return Enumerable.Range(1, 5).Select(index => new Forecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

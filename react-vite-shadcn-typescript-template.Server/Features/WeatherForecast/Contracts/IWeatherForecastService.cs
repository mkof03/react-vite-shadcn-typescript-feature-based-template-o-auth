using Forecast = react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.DTOs.WeatherForecast;

namespace react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.Contracts
{
    public interface IWeatherForecastService
    {
        IEnumerable<Forecast> GetForecasts();
    }
}

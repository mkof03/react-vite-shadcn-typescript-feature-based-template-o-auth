# Weather Forecast

The weather forecast is the example backend feature in this template. It generates five sample daily forecasts in memory.

## Structure

- `Contracts/IWeatherForecastService.cs` — service contract exposing the read operation.
- `DTOs/WeatherForecast.cs` — API response shape, including date, Celsius and Fahrenheit temperatures, and summary.
- `Services/WeatherForecastService.cs` — sample forecast generation.
- `Controllers/WeatherForecastController.cs` at the server root — HTTP endpoint that delegates to the feature service.
- `Program.cs` at the server root — scoped service registration.

## API and behavior

`GET /weatherforecast` returns five forecasts for the next five days, with random Celsius temperatures from -20 through 54 and a sample weather summary. The Fahrenheit value is derived from Celsius.

The endpoint uses the template's existing HTTP configuration. Forecasts are generated per request, with no external weather provider, database connection, or persistence.

## Verification

Run `dotnet build` from the server project. Start the server and use the existing server `.http` file or Swagger UI to call the endpoint and verify that it returns five records with the documented fields.

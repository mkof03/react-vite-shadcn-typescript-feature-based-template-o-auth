using Microsoft.AspNetCore.Mvc;
using react_vite_shadcn_typescript_template.Server.Authentication;
using react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.Contracts;
using react_vite_shadcn_typescript_template.Server.Features.WeatherForecast.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC registers the antiforgery filter through AddControllersWithViews.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.AddApplicationAuthentication();
builder.Services.AddScoped<IWeatherForecastService, WeatherForecastService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    if (!app.Environment.IsDevelopment())
    {
        context.Response.Headers["Content-Security-Policy"] =
            "default-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; " +
            "style-src 'self' 'unsafe-inline'; img-src 'self' data:";
    }
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("/index.html").AllowAnonymous();

app.Run();

public partial class Program;

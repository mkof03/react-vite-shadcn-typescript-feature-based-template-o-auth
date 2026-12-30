# Logging with Serilog

## Purpose

Use Serilog as the backend logging provider. Keep logging configuration in the `Serilog` section of `appsettings.json`, with environment-specific overrides where needed. Application startup should connect Serilog to configuration rather than hard-code sinks and log levels.

## Why Use It?

- **Structured logging:** Named properties make events easier to search and investigate.
- **Configuration-driven behavior:** Change levels and destinations through configuration rather than application logic.
- **ASP.NET Core integration:** Application services can use the standard `ILogger<T>` abstraction while Serilog handles output.
- **Flexible destinations:** Sinks support console output, rolling files, and centralized logging services.

## Setup

Use `Serilog.AspNetCore`, `Serilog.Settings.Configuration`, and the sink packages required by the configuration. Choose versions compatible with the application's target framework.

For the example below, include `Serilog.Sinks.Console` and `Serilog.Sinks.File`.

### appsettings.json

Merge this section into the application's existing configuration:

```json
{
  "Serilog": {
    "Using": [ "Serilog.Sinks.Console", "Serilog.Sinks.File" ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning"
      }
    },
    "Enrich": [ "FromLogContext" ],
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/application-.log",
          "rollingInterval": "Day",
          "rollOnFileSizeLimit": true,
          "fileSizeLimitBytes": 10485760,
          "retainedFileCountLimit": 14
        }
      }
    ]
  }
}
```

This example writes to the console and rolling files, with a 10 MiB size limit per file and up to 14 retained files. Adjust destinations and retention to the hosting environment; the file count is not a guaranteed number of days of history.

### ASP.NET Core Integration

Add the Serilog registration to the existing startup code before building the application:

```csharp
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, configuration) => configuration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

// Register the application's other services here.

var app = builder.Build();

app.UseSerilogRequestLogging();

// Configure the application's remaining middleware and endpoints here.

app.Run();
```

Request logging captures requests handled by middleware that follows it. Place it before the endpoints and middleware whose requests should be logged. Preserve the application's required middleware ordering.

## Logging Conventions

- Inject `ILogger<T>` into controllers and services instead of constructing loggers inside features.
- Use message templates with named properties rather than string interpolation, for example: `logger.LogInformation("Updated setting {SettingKey}", settingKey);`.
- Include useful identifiers and operation context. Pass exceptions to the logging method when reporting failures.
- Use `Information` for meaningful operational events, `Warning` for unexpected recoverable conditions, and `Error` for failures. Use `Debug` or `Trace` for detailed diagnostics.
- Treat expected request cancellation as normal control flow rather than an application error.
- Avoid logging the same exception repeatedly as it passes through application layers.
- Do not log passwords, access tokens, connection strings, payment details, or unfiltered request bodies. Include personal data only when necessary and appropriate.

## Configuration and Hosting

- Keep the shared baseline in `appsettings.json`; use `appsettings.<Environment>.json` or deployment configuration for environment-specific overrides.
- Keep logging destination credentials in the approved secret-management system.
- Confirm the deployed process can write to configured file destinations. Resolve relative paths against the application's runtime working directory when diagnosing file locations.
- For containers or multiple application instances, choose destinations appropriate to that environment rather than assuming one local file represents the entire application.
- Document the effective log destinations, retention, and environment overrides in project guidance. Verify that an application event reaches the configured destination after deployment.

## References

- [Serilog ASP.NET Core integration](https://github.com/serilog/serilog-aspnetcore)
- [Serilog JSON configuration](https://github.com/serilog/serilog-settings-configuration)
- [Serilog file sink](https://github.com/serilog/serilog-sinks-file)

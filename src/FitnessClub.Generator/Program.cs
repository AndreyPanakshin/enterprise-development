using FitnessClub.Generator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;

var builder = Host.CreateApplicationBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("nats")))
{
    throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:nats.");
}

builder.AddNatsClient("nats", configureOptions: options => options with { RetryOnInitialConnect = true });

if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
{
    builder.Logging.AddOpenTelemetry(options => options.IncludeFormattedMessage = true);
    builder.Services.AddOpenTelemetry().UseOtlpExporter();
}

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(options => options.Interval > TimeSpan.Zero && options.Interval <= TimeSpan.FromDays(1),
        "Интервал должен быть положительным и не больше суток.")
    .Validate(options => options.Halls is { Length: > 0 }
        && options.Halls.All(hall => !string.IsNullOrWhiteSpace(hall) && hall.Length <= 100),
        "Укажи хотя бы один зал. Длина названия не должна превышать 100 символов.")
    .ValidateOnStart();

builder.Services.AddSingleton<SessionGenerator>();
builder.Services.AddHostedService<GeneratorWorker>();

await builder.Build().RunAsync();

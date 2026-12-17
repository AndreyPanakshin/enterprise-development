using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FitnessClub.Infrastructure.Nats;

/// <summary>
/// Регистрация обмена данными фитнес-клуба через NATS.
/// </summary>
public static class SessionMessagingExtensions
{
    /// <summary>
    /// Подключает клиент NATS и фоновые обработчики тренировок.
    /// </summary>
    public static void AddTrainingSessionMessaging(this IHostApplicationBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("nats")))
        {
            throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:nats.");
        }

        builder.AddNatsClient("nats", configureOptions: options => options with { RetryOnInitialConnect = true });
        builder.Services.AddOptions<SessionConsumerOptions>()
            .BindConfiguration("SessionConsumer")
            .Validate(options => options.MaxDeliver > 0 && options.MaxMessages > 0,
                "Лимиты сообщений и попыток доставки должны быть положительными.")
            .Validate(options => options.AckWait > TimeSpan.Zero && options.RetryDelay > TimeSpan.Zero,
                "Интервалы ожидания должны быть положительными.")
            .Validate(options => options.PullTimeout >= TimeSpan.FromSeconds(3),
                "Время запроса сообщений должно составлять не менее трёх секунд.")
            .ValidateOnStart();

        builder.Services.AddOptions<SessionReferenceOptions>()
            .BindConfiguration("SessionReferences")
            .Validate(options => options.RefreshInterval >= TimeSpan.FromSeconds(1)
                && options.RefreshInterval <= TimeSpan.FromDays(1),
                "Интервал обновления справочника должен составлять от секунды до суток.")
            .Validate(options => options.MaxAge > options.RefreshInterval,
                "Срок хранения справочника должен превышать интервал обновления.")
            .ValidateOnStart();

        builder.Services.AddHostedService<SessionConsumer>();
        builder.Services.AddHostedService<SessionReferencePublisher>();
    }
}

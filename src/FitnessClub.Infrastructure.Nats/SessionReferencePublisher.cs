using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.Infrastructure.Nats;

/// <summary>
/// Публикует в JetStream идентификаторы существующих клиентов и тренеров.
/// </summary>
internal sealed class SessionReferencePublisher(
    INatsClient client,
    IServiceScopeFactory scopeFactory,
    IOptions<SessionReferenceOptions> options,
    ILogger<SessionReferencePublisher> logger) : BackgroundService
{
    /// <summary>
    /// Создаёт поток и обновляет справочник при запуске и затем по таймеру.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var jetStream = client.CreateJetStreamContext();
        var config = new StreamConfig(SessionSubjects.ReferenceStream, [SessionSubjects.References])
        {
            MaxMsgs = 1,
            MaxAge = options.Value.MaxAge,
            AllowDirect = true
        };

        await jetStream.CreateOrUpdateStreamAsync(config, stoppingToken);
        using var timer = new PeriodicTimer(options.Value.RefreshInterval);
        do
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var reader = scope.ServiceProvider.GetRequiredService<ISessionReferenceReader>();
                var references = await reader.GetAsync(stoppingToken);
                var ack = await jetStream.PublishAsync(
                    SessionSubjects.References, references, cancellationToken: stoppingToken);
                ack.EnsureSuccess();
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Не удалось обновить справочник клиентов и тренеров");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}

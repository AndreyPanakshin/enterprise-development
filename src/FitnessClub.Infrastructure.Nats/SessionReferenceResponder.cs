using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace FitnessClub.Infrastructure.Nats;

/// <summary>Возвращает генератору только идентификаторы существующих клиентов и тренеров.</summary>
internal sealed class SessionReferenceResponder(
    INatsClient client,
    IServiceScopeFactory scopeFactory,
    ILogger<SessionReferenceResponder> logger) : BackgroundService
{
    /// <summary>Обрабатывает запросы справочников через NATS Request-Reply.</summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var request in client.SubscribeAsync<byte[]>(
            SessionSubjects.References, cancellationToken: stoppingToken))
        {
            if (string.IsNullOrWhiteSpace(request.ReplyTo))
            {
                continue;
            }

            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var reader = scope.ServiceProvider.GetRequiredService<ISessionReferenceReader>();
                var references = await reader.GetAsync(stoppingToken);
                await request.ReplyAsync(references, cancellationToken: stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Не удалось вернуть справочники для генерации тренировок");
            }
        }
    }
}

using FitnessClub.Contracts;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.Generator;

/// <summary>Публикует персональные тренировки в JetStream.</summary>
internal sealed class GeneratorWorker(
    INatsClient client,
    SessionGenerator generator,
    IOptions<GeneratorOptions> options,
    ILogger<GeneratorWorker> logger) : BackgroundService
{
    /// <summary>Сохраняет сообщение и его идентификатор до подтверждения публикации.</summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var jetStream = client.CreateJetStreamContext();
        using var timer = new PeriodicTimer(options.Value.Interval);
        PersonalTrainingSessionCreateUpdateDto? pending = null;
        string? messageId = null;

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                if (pending is null)
                {
                    var reply = await client.RequestAsync<SessionReferences>(
                        SessionSubjects.References, cancellationToken: stoppingToken);
                    reply.EnsureSuccess();
                    pending = reply.Data is null ? null : generator.Generate(reply.Data);
                    if (pending is null)
                    {
                        logger.LogWarning("Нет клиентов или тренеров для записи на занятие");
                        continue;
                    }

                    messageId = Guid.NewGuid().ToString("N");
                }

                var ack = await jetStream.PublishAsync(
                    SessionSubjects.Create,
                    pending,
                    opts: new NatsJSPubOpts { MsgId = messageId },
                    cancellationToken: stoppingToken);
                ack.EnsureSuccess();
                logger.LogInformation("JetStream принял запись {MessageId} на {Start} в {Hall}",
                    messageId, pending.SessionDateTime, pending.HallName);
                pending = null;
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Ошибка генерации или отправки. Повтор через {Interval}",
                    options.Value.Interval);
            }
        }
    }
}

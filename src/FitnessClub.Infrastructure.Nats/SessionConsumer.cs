using System.ComponentModel.DataAnnotations;
using FitnessClub.Application.Contracts;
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
/// Получает записи из JetStream и передаёт их сервису персональных тренировок.
/// </summary>
internal sealed class SessionConsumer(
    INatsClient client,
    IServiceScopeFactory scopeFactory,
    IOptions<SessionConsumerOptions> options,
    ILogger<SessionConsumer> logger) : BackgroundService
{
    private const string StreamName = "FITNESSCLUB";
    private const string ConsumerName = "fitnessclub-api";

    /// <summary>
    /// Создаёт поток и постоянного потребителя с явным подтверждением доставки.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var jetStream = client.CreateJetStreamContext();
        var stream = new StreamConfig(StreamName, [SessionSubjects.Create])
        {
            MaxMsgs = options.Value.MaxMessages
        };
        var settings = new ConsumerConfig
        {
            Name = ConsumerName,
            DurableName = ConsumerName,
            FilterSubject = SessionSubjects.Create,
            AckPolicy = ConsumerConfigAckPolicy.Explicit,
            AckWait = options.Value.AckWait,
            MaxDeliver = options.Value.MaxDeliver
        };

        await jetStream.CreateOrUpdateStreamAsync(stream, stoppingToken);
        var consumer = await jetStream.CreateOrUpdateConsumerAsync(StreamName, settings, stoppingToken);
        logger.LogInformation("Подписка на {Subject} готова", SessionSubjects.Create);

        var pullOptions = new NatsJSConsumeOpts
        {
            MaxMsgs = 1,
            Expires = options.Value.PullTimeout,
            IdleHeartbeat = options.Value.PullTimeout / 3
        };
        await foreach (var message in consumer.ConsumeAsync<PersonalTrainingSessionCreateUpdateDto>(
            opts: pullOptions, cancellationToken: stoppingToken))
        {
            try
            {
                await HandleAsync(message, stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Не удалось отправить подтверждение в JetStream");
            }
        }
    }

    /// <summary>
    /// Различает ошибку данных, временный сбой и успешное сохранение.
    /// </summary>
    private async Task HandleAsync(
        INatsJSMsg<PersonalTrainingSessionCreateUpdateDto> message, CancellationToken cancellationToken)
    {
        var dto = message.Data;
        if (message.Error is not null || dto is null)
        {
            logger.LogWarning(message.Error, "Невозможно прочитать контракт тренировки");
            await message.AckTerminateAsync(cancellationToken: cancellationToken);
            return;
        }

        PersonalTrainingSessionDto saved;
        try
        {
            Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);
            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<
                IApplicationService<PersonalTrainingSessionDto, PersonalTrainingSessionCreateUpdateDto, int>>();
            saved = await service.Create(dto);
        }
        catch (Exception exception) when (exception is ValidationException or KeyNotFoundException or ArgumentException)
        {
            logger.LogWarning(exception, "Отклонена некорректная запись на тренировку");
            await message.AckTerminateAsync(cancellationToken: cancellationToken);
            return;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Ошибка сохранения тренировки, попытка {Attempt} из {MaxDeliver}",
                message.Metadata?.NumDelivered, options.Value.MaxDeliver);
            await message.NakAsync(options.Value.RetryDelay, cancellationToken);
            return;
        }

        await message.AckAsync(cancellationToken: cancellationToken);
        logger.LogInformation("Сохранена тренировка с ID {Id}", saved.Id);
    }
}

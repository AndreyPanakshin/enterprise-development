namespace FitnessClub.Infrastructure.Nats;

/// <summary>
/// Параметры обновления справочника клиентов и тренеров в JetStream.
/// </summary>
internal sealed class SessionReferenceOptions
{
    /// <summary>
    /// Интервал между публикациями справочника.
    /// </summary>
    public TimeSpan RefreshInterval { get; set; }

    /// <summary>
    /// Срок хранения справочника в потоке.
    /// </summary>
    public TimeSpan MaxAge { get; set; }
}

namespace FitnessClub.Infrastructure.Nats;

/// <summary>
/// Ограничения хранения и повторной доставки записей.
/// </summary>
internal sealed class SessionConsumerOptions
{
    /// <summary>
    /// Максимальное число сообщений в потоке.
    /// </summary>
    public int MaxMessages { get; set; }

    /// <summary>
    /// Максимальное количество доставок одного сообщения.
    /// </summary>
    public int MaxDeliver { get; set; }

    /// <summary>
    /// Время ожидания подтверждения обработки.
    /// </summary>
    public TimeSpan AckWait { get; set; }

    /// <summary>
    /// Предельное время одного запроса сообщений из потока.
    /// </summary>
    public TimeSpan PullTimeout { get; set; }

    /// <summary>
    /// Пауза перед повторной доставкой при временной ошибке.
    /// </summary>
    public TimeSpan RetryDelay { get; set; }
}

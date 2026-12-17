namespace FitnessClub.Generator;

/// <summary>
/// Параметры генерации персональных тренировок.
/// </summary>
public sealed class GeneratorOptions
{
    /// <summary>
    /// Интервал между отправками.
    /// </summary>
    public TimeSpan Interval { get; set; }

    /// <summary>
    /// Названия залов клуба.
    /// </summary>
    public string[] Halls { get; set; } = [];
}

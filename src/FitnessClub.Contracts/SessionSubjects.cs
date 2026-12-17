namespace FitnessClub.Contracts;

/// <summary>
/// Темы и потоки обмена данными о персональных тренировках
/// </summary>
public static class SessionSubjects
{
    /// <summary>
    /// Запись на персональную тренировку
    /// </summary>
    public const string Create = "fitnessclub.sessions.create";

    /// <summary>
    /// Поток JetStream с последней версией справочника
    /// </summary>
    public const string ReferenceStream = "FITNESSCLUB_REFERENCES";

    /// <summary>
    /// Идентификаторы клиентов и тренеров для генерации тренировок
    /// </summary>
    public const string References = "fitnessclub.sessions.references";
}

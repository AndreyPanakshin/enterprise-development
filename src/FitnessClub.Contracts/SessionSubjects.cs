namespace FitnessClub.Contracts;

/// <summary>
/// Темы обмена данными о персональных тренировках
/// </summary>
public static class SessionSubjects
{
    /// <summary>
    /// Запись на персональную тренировку
    /// </summary>
    public const string Create = "fitnessclub.sessions.create";

    /// <summary>
    /// Запрос актуальных идентификаторов клиентов и тренеров
    /// </summary>
    public const string References = "fitnessclub.sessions.references";
}

using FitnessClub.Contracts;

namespace FitnessClub.Application.Contracts.PersonalTrainingSessions;

/// <summary>
/// Чтение справочников для записи на тренировку.
/// </summary>
public interface ISessionReferenceReader
{
    /// <summary>
    /// Возвращает только идентификаторы клиентов и тренеров.
    /// </summary>
    public Task<SessionReferences> GetAsync(CancellationToken cancellationToken);
}

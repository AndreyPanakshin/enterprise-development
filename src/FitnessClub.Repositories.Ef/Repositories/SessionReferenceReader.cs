using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Contracts;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Repositories.Ef.Repositories;

/// <summary>
/// Загружает идентификаторы участников тренировок из MySQL.
/// </summary>
public sealed class SessionReferenceReader(FitnessClubDbContext context) : ISessionReferenceReader
{
    /// <summary>
    /// Получает оба списка одним запросом без загрузки персональных данных.
    /// </summary>
    public async Task<SessionReferences> GetAsync(CancellationToken cancellationToken)
    {
        var ids = await context.Members
            .Select(member => new { member.Id, IsTrainer = false })
            .Concat(context.Trainers.Select(trainer => new { trainer.Id, IsTrainer = true }))
            .ToListAsync(cancellationToken);

        return new SessionReferences(
            ids.Where(item => !item.IsTrainer).Select(item => item.Id).ToArray(),
            ids.Where(item => item.IsTrainer).Select(item => item.Id).ToArray());
    }
}

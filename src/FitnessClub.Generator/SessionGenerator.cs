using Bogus;
using FitnessClub.Contracts;
using Microsoft.Extensions.Options;

namespace FitnessClub.Generator;

/// <summary>
/// Создаёт записи на персональные тренировки из актуальных данных клуба.
/// </summary>
public sealed class SessionGenerator(IOptions<GeneratorOptions> options)
{
    /// <summary>
    /// Возвращает одну тренировку или пропускает генерацию при пустом справочнике.
    /// </summary>
    public PersonalTrainingSessionCreateUpdateDto? Generate(SessionReferences references)
    {
        if (references.MemberIds is not { Length: > 0 } || references.TrainerIds is not { Length: > 0 })
        {
            return null;
        }

        return new Faker<PersonalTrainingSessionCreateUpdateDto>()
            .RuleFor(session => session.MemberId, faker => faker.PickRandom<int>(references.MemberIds))
            .RuleFor(session => session.TrainerId, faker => faker.PickRandom<int>(references.TrainerIds))
            .RuleFor(session => session.SessionDateTime,
                faker => faker.Date.Soon(30, DateTime.Today.AddDays(1)).Date.AddHours(faker.Random.Int(8, 20)))
            .RuleFor(session => session.HallName, faker => faker.PickRandom<string>(options.Value.Halls))
            .RuleFor(session => session.IsTrial, faker => faker.Random.Bool())
            .Generate();
    }
}

using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts;
using FitnessClub.Generator;
using Microsoft.Extensions.Options;

namespace FitnessClub.Tests;

/// <summary>
/// Проверки правил генерации тренировок.
/// </summary>
public sealed class SessionGeneratorTests
{
    private readonly SessionGenerator _generator = new(Options.Create(new GeneratorOptions
    {
        Halls = ["Зал A", "Зал C"]
    }));

    /// <summary>
    /// Генератор использует только существующие идентификаторы и заданные залы.
    /// </summary>
    [Fact]
    public void GenerateUsesAvailableReferences()
    {
        var references = new SessionReferences([12, 57], [23, 81]);
        var today = DateTime.Today;
        for (var index = 0; index < 30; index++)
        {
            var session = _generator.Generate(references);
            Assert.NotNull(session);
            Assert.Contains(session.MemberId, references.MemberIds);
            Assert.Contains(session.TrainerId, references.TrainerIds);
            Assert.True(session.HallName is "Зал A" or "Зал C");
            Assert.True(session.SessionDateTime > today);
            Assert.InRange(session.SessionDateTime.Hour, 8, 20);
            Assert.True(Validator.TryValidateObject(session, new ValidationContext(session), null, true));
        }
    }

    /// <summary>
    /// Запись невозможна без клиента или тренера.
    /// </summary>
    [Fact]
    public void GenerateSkipsEmptyReferences()
    {
        Assert.Null(_generator.Generate(new SessionReferences([], [3])));
        Assert.Null(_generator.Generate(new SessionReferences([4], [])));
    }

    /// <summary>
    /// Контракт отклоняет неверные ссылки, пустое название зала и отсутствие даты.
    /// </summary>
    [Theory]
    [InlineData(0, 7, "Зал A", true)]
    [InlineData(3, -1, "Зал B", true)]
    [InlineData(3, 7, "  ", true)]
    [InlineData(3, 7, "Зал C", false)]
    public void RejectsInvalidSession(int memberId, int trainerId, string hall, bool hasDate)
    {
        var session = new PersonalTrainingSessionCreateUpdateDto
        {
            MemberId = memberId,
            TrainerId = trainerId,
            HallName = hall,
            SessionDateTime = hasDate ? new DateTime(2026, 12, 20, 10, 0, 0) : default
        };

        Assert.False(Validator.TryValidateObject(session, new ValidationContext(session), null, true));
    }
}

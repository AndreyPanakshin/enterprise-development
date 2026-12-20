using System.ComponentModel.DataAnnotations;
using FitnessClub.Application.Contracts.Trainers;

namespace FitnessClub.Client.Models;

/// <summary>
/// Данные тренера и выбранная в справочнике специализация.
/// </summary>
public sealed class TrainerForm : PersonForm
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите специализацию.")]
    public int SpecializationId { get; set; }

    [Range(0, 100, ErrorMessage = "Укажите стаж от 0 до 100 лет.")]
    public int Experience { get; set; }

    public static TrainerForm From(TrainerDto? trainer) => trainer is null ? new() : new()
    {
        LastName = trainer.LastName,
        FirstName = trainer.FirstName,
        Patronymic = trainer.Patronymic,
        Gender = trainer.Gender,
        BirthDate = trainer.DateOfBirth,
        PassportNumber = trainer.PassportNumber,
        SpecializationId = trainer.SpecializationId,
        Experience = trainer.ExperienceYears
    };

    public TrainerCreateUpdateDto ToInput() => new(PassportNumber.Trim(), LastName.Trim(), FirstName.Trim(),
        Patronymic?.Trim(), Gender, BirthDate!.Value, SpecializationId, Experience);
}

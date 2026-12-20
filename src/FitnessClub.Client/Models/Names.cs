using FitnessClub.Application.Contracts.Members;
using FitnessClub.Application.Contracts.Trainers;

namespace FitnessClub.Client.Models;

/// <summary>
/// Отображение имён в списках, формах и отчётах.
/// </summary>
internal static class Names
{
    public static string Full(MemberDto member) =>
        $"{member.LastName} {member.FirstName} {member.Patronymic}".TrimEnd();

    public static string Full(TrainerDto trainer) =>
        $"{trainer.LastName} {trainer.FirstName} {trainer.Patronymic}".TrimEnd();
}

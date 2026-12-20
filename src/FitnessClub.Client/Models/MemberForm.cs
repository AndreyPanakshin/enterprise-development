using System.ComponentModel.DataAnnotations;
using FitnessClub.Application.Contracts.Members;

namespace FitnessClub.Client.Models;

/// <summary>
/// Редактирование клиента и срока действия его абонемента.
/// </summary>
public sealed class MemberForm : PersonForm
{
    [Required(ErrorMessage = "Укажите телефон."), MaxLength(30)]
    [Phone(ErrorMessage = "Проверьте номер телефона.")]
    public string Phone { get; set; } = "";

    public DateOnly Start { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly End { get; set; } = DateOnly.FromDateTime(DateTime.Today).AddMonths(1);

    public static MemberForm From(MemberDto? member) => member is null ? new() : new()
    {
        LastName = member.LastName,
        FirstName = member.FirstName,
        Patronymic = member.Patronymic,
        Gender = member.Gender,
        BirthDate = member.DateOfBirth,
        PassportNumber = member.PassportNumber,
        Phone = member.PhoneNumber,
        Start = member.MembershipStartDate,
        End = member.MembershipEndDate
    };

    public MemberCreateUpdateDto ToInput() => new(PassportNumber.Trim(), LastName.Trim(), FirstName.Trim(),
        Patronymic?.Trim(), Gender, BirthDate!.Value, Phone.Trim(), Start, End);

    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var error in base.Validate(validationContext))
        {
            yield return error;
        }

        if (End <= Start)
        {
            yield return new ValidationResult("Дата окончания абонемента должна быть позже даты начала.", [nameof(End)]);
        }
    }
}

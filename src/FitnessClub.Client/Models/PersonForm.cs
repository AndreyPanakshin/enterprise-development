using System.ComponentModel.DataAnnotations;
using FitnessClub.Domain.Enums;

namespace FitnessClub.Client.Models;

/// <summary>
/// Общие поля карточек клиента и тренера.
/// </summary>
public abstract class PersonForm : IValidatableObject
{
    [Required(ErrorMessage = "Укажите фамилию."), MaxLength(50)]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Укажите имя."), MaxLength(50)]
    public string FirstName { get; set; } = "";

    [MaxLength(50)]
    public string? Patronymic { get; set; }

    [Required(ErrorMessage = "Укажите номер паспорта."), MaxLength(20)]
    public string PassportNumber { get; set; } = "";

    [Required(ErrorMessage = "Укажите дату рождения.")]
    public DateOnly? BirthDate { get; set; }

    public Gender Gender { get; set; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BirthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult("Дата рождения не может быть в будущем.", [nameof(BirthDate)]);
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Contracts;

/// <summary>
/// Данные для создания или изменения персональной тренировки
/// </summary>
public sealed class PersonalTrainingSessionCreateUpdateDto : IValidatableObject
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    [Range(1, int.MaxValue)]
    public int MemberId { get; set; }

    /// <summary>
    /// Идентификатор тренера
    /// </summary>
    [Range(1, int.MaxValue)]
    public int TrainerId { get; set; }

    /// <summary>
    /// Дата и время начала занятия
    /// </summary>
    public DateTime SessionDateTime { get; set; }

    /// <summary>
    /// Название зала
    /// </summary>
    [Required, MaxLength(100)]
    public string HallName { get; set; } = string.Empty;

    /// <summary>
    /// Признак пробного занятия
    /// </summary>
    public bool IsTrial { get; set; }

    /// <summary>
    /// Проверяет, что время тренировки задано
    /// </summary>
    /// <param name="validationContext">Контекст валидации</param>
    /// <returns>Перечень результатов валидации</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SessionDateTime == default)
        {
            yield return new ValidationResult("Укажи время занятия.", [nameof(SessionDateTime)]);
        }
    }
}

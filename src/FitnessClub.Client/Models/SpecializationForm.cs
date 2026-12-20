using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Client.Models;

/// <summary>
/// Название специализации для формы добавления и редактирования.
/// </summary>
public sealed class SpecializationForm
{
    [Required(ErrorMessage = "Укажите название специализации."), MaxLength(100)]
    public string Name { get; set; } = "";
}

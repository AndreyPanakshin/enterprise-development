namespace FitnessClub.Contracts;

/// <summary>
/// Идентификаторы клиентов и тренеров для записи на тренировку
/// </summary>
public sealed record SessionReferences(int[] MemberIds, int[] TrainerIds);

using FitnessClub.Client.Services;

namespace FitnessClub.Client.Models;

/// <summary>
/// Имена участников расписания по их идентификаторам.
/// </summary>
internal sealed class Participants
{
    public Dictionary<int, string> Members { get; private set; } = [];
    public Dictionary<int, string> Trainers { get; private set; } = [];

    public async Task LoadAsync(ClubApi api, CancellationToken token)
    {
        var members = api.Members.ListAsync(token);
        var trainers = api.Trainers.ListAsync(token);
        await Task.WhenAll(members, trainers);
        Members = (await members).ToDictionary(m => m.Id, Names.Full);
        Trainers = (await trainers).ToDictionary(t => t.Id, Names.Full);
    }

    public string Member(int id) => Members.GetValueOrDefault(id, "Клиент не найден");
    public string Trainer(int id) => Trainers.GetValueOrDefault(id, "Тренер не найден");
}

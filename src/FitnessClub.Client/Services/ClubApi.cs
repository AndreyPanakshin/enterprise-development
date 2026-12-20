using FitnessClub.Application.Contracts.Members;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Application.Contracts.Specializations;
using FitnessClub.Application.Contracts.Trainers;
using FitnessClub.Contracts;

namespace FitnessClub.Client.Services;

/// <summary>
/// Запросы к серверу фитнес-клуба через общий адрес клиентского приложения.
/// </summary>
public sealed class ClubApi(HttpClient http)
{
    public EntityApi<MemberDto, MemberCreateUpdateDto> Members { get; } =
        new(http, "api/members", ClubJson.Default.ListMemberDto, ClubJson.Default.MemberCreateUpdateDto);

    public EntityApi<TrainerDto, TrainerCreateUpdateDto> Trainers { get; } =
        new(http, "api/trainers", ClubJson.Default.ListTrainerDto, ClubJson.Default.TrainerCreateUpdateDto);

    public EntityApi<SpecializationDto, SpecializationCreateUpdateDto> Specializations { get; } =
        new(http, "api/specializations", ClubJson.Default.ListSpecializationDto, ClubJson.Default.SpecializationCreateUpdateDto);

    public EntityApi<PersonalTrainingSessionDto, PersonalTrainingSessionCreateUpdateDto> Sessions { get; } =
        new(http, "api/trainingsessions", ClubJson.Default.ListPersonalTrainingSessionDto,
            ClubJson.Default.PersonalTrainingSessionCreateUpdateDto);

    public Task<List<TrainerDto>> ExperiencedAsync(CancellationToken token)
    {
        return ApiResponse.ReadAsync(http, "api/analytics/experienced-trainers", ClubJson.Default.ListTrainerDto, token);
    }

    public Task<List<TrainerDto>> TopAsync(CancellationToken token)
    {
        return ApiResponse.ReadAsync(http, "api/analytics/top-trainers", ClubJson.Default.ListTrainerDto, token);
    }

    public Task<List<MemberDto>> ExpiredAsync(CancellationToken token)
    {
        return ApiResponse.ReadAsync(http, "api/analytics/expired-subscriptions", ClubJson.Default.ListMemberDto, token);
    }

    public Task<List<PersonalTrainingSessionDto>> MonthAsync(string hall, CancellationToken token)
    {
        var url = $"api/analytics/current-month-sessions?hallName={Uri.EscapeDataString(hall.Trim())}";
        return ApiResponse.ReadAsync(http, url, ClubJson.Default.ListPersonalTrainingSessionDto, token);
    }

    public Task<bool> IsFreeAsync(string hall, DateTime time, CancellationToken token)
    {
        var date = FormattableString.Invariant($"{time:yyyy-MM-ddTHH:mm:ss}");
        var url = $"api/analytics/hall-availability?hallName={Uri.EscapeDataString(hall.Trim())}&checkTime={date}";
        return ApiResponse.ReadAsync(http, url, ClubJson.Default.Boolean, token);
    }
}

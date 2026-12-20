using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessClub.Application.Contracts.Members;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Application.Contracts.Specializations;
using FitnessClub.Application.Contracts.Trainers;
using FitnessClub.Contracts;

namespace FitnessClub.Client.Services;

/// <summary>
/// Формат запросов и ответов соответствует стандартным настройкам ASP.NET Core.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(List<MemberDto>))]
[JsonSerializable(typeof(List<TrainerDto>))]
[JsonSerializable(typeof(List<SpecializationDto>))]
[JsonSerializable(typeof(List<PersonalTrainingSessionDto>))]
[JsonSerializable(typeof(MemberCreateUpdateDto))]
[JsonSerializable(typeof(TrainerCreateUpdateDto))]
[JsonSerializable(typeof(SpecializationCreateUpdateDto))]
[JsonSerializable(typeof(PersonalTrainingSessionCreateUpdateDto))]
[JsonSerializable(typeof(bool))]
internal partial class ClubJson : JsonSerializerContext;

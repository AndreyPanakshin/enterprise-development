using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;

namespace FitnessClub.Client.Services;

/// <summary>
/// Общие операции четырёх контроллеров на базе BaseEntityController.
/// </summary>
public sealed class EntityApi<TItem, TInput>(
    HttpClient http, string route, JsonTypeInfo<List<TItem>> itemsType, JsonTypeInfo<TInput> inputType)
{
    public Task<List<TItem>> ListAsync(CancellationToken token)
    {
        return ApiResponse.ReadAsync(http, route, itemsType, token);
    }

    public async Task SaveAsync(int? id, TInput input, CancellationToken token)
    {
        using var response = id.HasValue
            ? await http.PutAsJsonAsync($"{route}/{id}", input, inputType, token)
            : await http.PostAsJsonAsync(route, input, inputType, token);
        await ApiResponse.CheckAsync(response, token);
    }

    public async Task DeleteAsync(int id, CancellationToken token)
    {
        using var response = await http.DeleteAsync($"{route}/{id}", token);
        await ApiResponse.CheckAsync(response, token);
    }
}

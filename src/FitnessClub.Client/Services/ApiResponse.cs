using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace FitnessClub.Client.Services;

/// <summary>
/// Преобразует ошибки REST API в сообщения для пользователя.
/// </summary>
internal static class ApiResponse
{
    public static async Task<T> ReadAsync<T>(HttpClient http, string url, JsonTypeInfo<T> type, CancellationToken token)
    {
        using var response = await http.GetAsync(url, token);
        await CheckAsync(response, token);
        if (!IsJson(response.Content))
        {
            throw new ApiException("Вместо данных сервер вернул ответ неизвестного формата.");
        }

        return await response.Content.ReadFromJsonAsync(type, token)
            ?? throw new ApiException("Сервер вернул пустой ответ.");
    }

    public static async Task CheckAsync(HttpResponseMessage response, CancellationToken token)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => await ReadValidationAsync(response.Content, token),
            HttpStatusCode.NotFound => "Запись или связанные данные не найдены. Обновите список.",
            HttpStatusCode.Conflict => "Удаление невозможно. Сначала удалите или измените связанные записи.",
            HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout
                => "Сервер фитнес-клуба недоступен. Повторите попытку позже.",
            _ => $"Сервер не смог выполнить запрос (код {(int)response.StatusCode})."
        };
        throw new ApiException(message);
    }

    private static bool IsJson(HttpContent content)
    {
        var mediaType = content.Headers.ContentType?.MediaType;
        return string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase)
            || mediaType?.EndsWith("+json", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static async Task<string> ReadValidationAsync(HttpContent content, CancellationToken token)
    {
        const string fallback = "Проверьте заполнение полей.";
        var body = (await content.ReadAsStringAsync(token)).Trim();
        if (body.Length == 0 || !IsJson(content))
        {
            return content.Headers.ContentType?.MediaType == "text/plain" && body.Length is > 0 and <= 400
                ? body : fallback;
        }

        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var text = root.GetString();
            return string.IsNullOrWhiteSpace(text) ? fallback : text;
        }

        if (root.ValueKind != JsonValueKind.Object)
        {
            return fallback;
        }

        if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
        {
            var messages = errors.EnumerateObject()
                .Where(field => field.Value.ValueKind == JsonValueKind.Array)
                .SelectMany(field => field.Value.EnumerateArray())
                .Where(item => item.ValueKind == JsonValueKind.String)
                .Select(item => item.GetString())
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .Distinct()
                .ToArray();
            if (messages.Length > 0)
            {
                return string.Join(" ", messages);
            }
        }

        return root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String
            ? detail.GetString() ?? fallback : fallback;
    }
}

/// <summary>
/// Сообщение об ошибке, которое можно показать на странице.
/// </summary>
internal sealed class ApiException(string message) : Exception(message);

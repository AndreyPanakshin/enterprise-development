using System.Text.Json;
using FitnessClub.Client.Services;
using Microsoft.AspNetCore.Components;

namespace FitnessClub.Client.Components;

/// <summary>
/// Отменяет запросы при переходе на другую страницу и исключает повторную отправку формы.
/// </summary>
public abstract class ApiPage : ComponentBase, IDisposable
{
    private readonly CancellationTokenSource _lifetime = new();

    protected bool Busy { get; private set; }
    protected string? Error { get; private set; }
    protected string? Message { get; set; }
    protected CancellationToken Lifetime => _lifetime.Token;

    protected void ClearNotice()
    {
        Error = null;
        Message = null;
    }

    protected async Task RunAsync(Func<CancellationToken, Task> action)
    {
        if (Busy || _lifetime.IsCancellationRequested)
        {
            return;
        }

        ClearNotice();
        Busy = true;
        try
        {
            await action(Lifetime);
        }
        catch (ApiException exception)
        {
            Error = exception.Message;
        }
        catch (HttpRequestException)
        {
            Error = "Не удалось подключиться к серверу. Проверьте соединение и повторите запрос.";
        }
        catch (OperationCanceledException)
        {
            if (!_lifetime.IsCancellationRequested)
            {
                Error = "Сервер не ответил вовремя. Обновите список перед повторной отправкой.";
            }
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException)
        {
            Error = "Не удалось прочитать ответ сервера. Попробуйте обновить данные.";
        }
        finally
        {
            Busy = false;
        }
    }

    public void Dispose()
    {
        _lifetime.Cancel();
        _lifetime.Dispose();
        GC.SuppressFinalize(this);
    }
}

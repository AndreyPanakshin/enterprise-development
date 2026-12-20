using FitnessClub.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FitnessClub.Client.Components;

/// <summary>
/// Список с поиском, постраничным выводом и общей логикой редактирования.
/// </summary>
public partial class Catalog<TItem, TForm, TInput>
    where TItem : class
    where TForm : class
{
    private const int PageSize = 10;
    private List<TItem> _items = [];
    private List<TItem> _filtered = [];
    private HashSet<int> _newIds = [];
    private int _page = 1;
    private int? _editingId;
    private TForm? _form;
    private string _query = "";
    private string _order = "recent";
    private bool _live = true;
    private DateTime? _loadedAt;

    [Inject] private IJSRuntime Js { get; set; } = default!;
    [Parameter, EditorRequired] public string Title { get; set; } = "";
    [Parameter, EditorRequired] public string AddLabel { get; set; } = "";
    [Parameter, EditorRequired] public string Placeholder { get; set; } = "";
    [Parameter, EditorRequired] public EntityApi<TItem, TInput> Source { get; set; } = default!;
    [Parameter, EditorRequired] public Func<TItem, int> Id { get; set; } = default!;
    [Parameter, EditorRequired] public Func<TItem, string> SearchText { get; set; } = default!;
    [Parameter, EditorRequired] public Func<TItem?, TForm> Edit { get; set; } = default!;
    [Parameter, EditorRequired] public Func<TForm, TInput> ToInput { get; set; } = default!;
    [Parameter, EditorRequired] public RenderFragment Columns { get; set; } = default!;
    [Parameter, EditorRequired] public RenderFragment<TItem> Row { get; set; } = default!;
    [Parameter, EditorRequired] public RenderFragment<TForm> Fields { get; set; } = default!;
    [Parameter] public Func<CancellationToken, Task>? LoadReferences { get; set; }
    [Parameter] public Func<TItem, DateTime>? Date { get; set; }

    private bool AutoRefresh => Date is not null;

    protected override async Task OnInitializedAsync()
    {
        if (AutoRefresh)
        {
            _ = WatchAsync(Lifetime);
        }

        await ReloadAsync();
    }

    private async Task WatchAsync(CancellationToken token)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
        try
        {
            while (await timer.WaitForNextTickAsync(token))
            {
                if (_live && !Busy && _form is null)
                {
                    var refresh = ReloadAsync();
                    await InvokeAsync(StateHasChanged);
                    await refresh;
                    if (!token.IsCancellationRequested)
                    {
                        await InvokeAsync(StateHasChanged);
                    }
                }
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return;
        }
    }

    private Task ReloadAsync() => RunAsync(LoadAsync);

    private async Task LoadAsync(CancellationToken token)
    {
        var items = await Source.ListAsync(token);
        if (LoadReferences is not null)
        {
            await LoadReferences(token);
        }

        if (AutoRefresh && _loadedAt.HasValue)
        {
            _newIds = items.Select(Id).Except(_items.Select(Id)).ToHashSet();
        }

        _items = items;
        _loadedAt = DateTime.Now;
        Filter();
    }

    private void FirstPage()
    {
        _page = 1;
        Filter();
    }

    private void Filter()
    {
        var query = _query.Trim();
        var rows = query.Length == 0 ? _items :
            _items.Where(item => SearchText(item).Contains(query, StringComparison.OrdinalIgnoreCase));
        _filtered = _order == "time" && Date is not null
            ? rows.OrderBy(Date).ThenBy(Id).ToList()
            : rows.OrderByDescending(Id).ToList();
        _page = Math.Min(_page, Math.Max(1, (_filtered.Count + PageSize - 1) / PageSize));
    }

    private void Open(TItem? item)
    {
        ClearNotice();
        _editingId = item is null ? null : Id(item);
        _form = Edit(item);
    }

    private void Close()
    {
        ClearNotice();
        _form = null;
        _editingId = null;
    }

    private Task SaveAsync()
    {
        return RunAsync(async token =>
        {
            await Source.SaveAsync(_editingId, ToInput(_form!), token);
            Close();
            _query = "";
            _order = "recent";
            _page = 1;
            await LoadAsync(token);
            Message = "Запись сохранена.";
        });
    }

    private async Task DeleteAsync(TItem item)
    {
        if (await Js.InvokeAsync<bool>("confirm", $"Удалить запись «{SearchText(item)}»?"))
        {
            await RunAsync(async token =>
            {
                await Source.DeleteAsync(Id(item), token);
                await LoadAsync(token);
                Message = "Запись удалена.";
            });
        }
    }
}

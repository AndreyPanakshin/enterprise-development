var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpForwarder();

if (!Uri.TryCreate(builder.Configuration["ApiEndpoint"], UriKind.Absolute, out var api)
    || api.Scheme is not ("http" or "https"))
{
    throw new InvalidOperationException("Не задан адрес API. Запустите проект через FitnessClub.AppHost.");
}

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapStaticAssets();
app.MapForwarder("/api/{**path}", api.AbsoluteUri);
app.MapFallbackToFile("index.html");

app.Run();

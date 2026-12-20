var builder = WebApplication.CreateBuilder(args);

var apiUrl = builder.Configuration["CarWashApiUrl"];
if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var apiAddress) || apiAddress.Scheme is not ("http" or "https"))
{
    throw new InvalidOperationException("Укажи адрес API в параметре CarWashApiUrl или запусти CarWash.AppHost.");
}

builder.Services.AddHttpForwarder();

var app = builder.Build();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.MapForwarder("/api/{**path}", apiAddress.AbsoluteUri);
app.MapFallbackToFile("index.html");

app.Run();

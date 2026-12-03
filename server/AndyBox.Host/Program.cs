using AndyBox.Host;
using AndyBox.Sdk;
using ChattyCathy.Server;
using GuessWhom.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<Sessions>();
builder.Services.AddSingleton<Games>();
builder.Services.AddSingleton<Updates>();

// Add new games here:
builder.Services.AddSingleton<IGame, ChattyCathyGame>();
builder.Services.AddSingleton<IGame, GuessWhomGame>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapAndyBoxApi();
app.MapHub<GameHub>("/hub");
app.MapFallbackToFile("index.html");

app.Lifetime.ApplicationStarted.Register(PrintStartupMessage);

void PrintStartupMessage()
{
    var address = LanAddress.Find();
    if (address == null)
    {
        address = "localhost";
    }

    Console.WriteLine($"\n  AndyBox is running on: http://{address}:5000\n");
}

app.Run();

// =============================================================================
// Program.cs — 程序入口，整个 Web 服务的「总装配车间」
// =============================================================================

using GameServer.Data;
using GameServer.Endpoints;
using GameServer.Protocol;
using GameServer.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.Configure<WebSocketSettings>(
    builder.Configuration.GetSection(WebSocketSettings.SectionName));

builder.Services.AddScoped<AuthService>();

builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<SessionManager>();
builder.Services.AddSingleton<IMessageCodec, JsonMessageCodec>();
builder.Services.AddSingleton<MessageDispatcher>();
builder.Services.AddSingleton<WebSocketConnectionHandler>();
builder.Services.AddHostedService<HeartbeatService>();

var app = builder.Build();

app.Services.GetRequiredService<WebSocketConnectionHandler>().RegisterHandlers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapAuthEndpoints();
app.MapWebSocketEndpoints();

app.Run();

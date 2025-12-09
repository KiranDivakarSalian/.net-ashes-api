using Ashes.Data;
using Microsoft.EntityFrameworkCore;
using Ashes.Api.Hubs;
using Ashes.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<MatchDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// SignalR
builder.Services.AddSignalR();

// Broadcast service
builder.Services.AddSingleton<MatchBroadcastService>();

// Background service to simulate balls
builder.Services.AddHostedService<SimulatedBallProducer>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.MapHub<MatchHub>("/matchhub");

app.Run();
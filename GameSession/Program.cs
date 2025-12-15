using GameSession.Repository.EntityFramework;
using GameSession.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services
    .AddScoped<ISessionService, SessionService>()
    .AddScoped(typeof(IGameSessionRepository<>), typeof(GameSessionRepository<>));

builder.Services.AddDbContext<GameSessionDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("GameSession")));

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

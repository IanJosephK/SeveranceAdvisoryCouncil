using Microsoft.EntityFrameworkCore;
using SeveranceAdviceBureau.Api.Data;
using SeveranceAdviceBureau.Api.Repositories;
using SeveranceAdviceBureau.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<BureauDbContext>(options =>
    options.UseSqlite("Data Source=bureau.db"));

var geminiKey = builder.Configuration["GEMINI_API_KEY"]
    ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrEmpty(geminiKey))
{
    builder.Services.AddSingleton<ILlmResponseStreamingClient, MockStreamingClient>();
}
else
{
    builder.Services.AddHttpClient<ILlmResponseStreamingClient, LlmResponseStreamingClient>();
}
builder.Services.AddScoped<ICounselService, CounselService>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BureauDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors();
app.MapControllers();

app.Run();

public partial class Program { }

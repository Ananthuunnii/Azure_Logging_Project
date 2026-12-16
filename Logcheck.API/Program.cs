using Logcheck.Application.Interfaces;
using Logcheck.Application.Services;
using Logcheck.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUserRepositiories, UserRepositiories>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Logging.AddAzureWebAppDiagnostics();
builder.Services.AddControllers();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
    
app.UseHttpsRedirection();

app.MapControllers();

app.Logger.LogInformation("the application started____________");
app.Logger.LogWarning("THe warning message of Test");
app.Logger.LogError("something get error while login");

app.Run();

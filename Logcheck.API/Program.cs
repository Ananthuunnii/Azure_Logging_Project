using Logcheck.Application.Interfaces;
using Logcheck.Application.Services;
using Logcheck.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUserRepositiories, UserRepositiories>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
    
app.UseHttpsRedirection();

app.MapControllers();

app.Run();

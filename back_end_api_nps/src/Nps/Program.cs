using MediatR;
using Nps.Application.Common.Interfaces;
using Nps.Application.Contracts.Persistence;
using Nps.Infrastructure.Persistence;
using Nps.Infrastructure.Services;
using Nps.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services
//builder.Services.AddMediatR(typeof(Program));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
using MeteorologicalHub.Application.Interfaces;
using MeteorologicalHub.Application.Services;
using MeteorologicalHub.Domain.Interfaces;
using MeteorologicalHub.Infrastructure.Persistence;
using MeteorologicalHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' não encontrada.");

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        connectionString,
        npgsql =>
        {
            npgsql.UseNetTopologySuite();
        });
});

builder.Services.AddScoped<
    IInterpolatedRecordRepository,
    InterpolatedRecordRepository>();

builder.Services.AddScoped<
    IInterpolatedRecordService,
    InterpolatedRecordService>();

builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
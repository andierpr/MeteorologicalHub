using Swashbuckle.AspNetCore.Annotations;

namespace MeteorologicalHub.Application.DTOs;

public class InterpolatedRecordFilterDto
{
    [SwaggerSchema(Description = "ID da fazenda Exemplo (int: 1)")]
    public int FarmId { get; set; }

    [SwaggerSchema(Description = "ID da lavoura Exemplo (int: 1)")]
    public int CropId { get; set; }

    [SwaggerSchema(Description = "Data em UTC (ISO 8601: 2026-06-08T12:00:00Z)")]
    public DateTime DateTime { get; set; }

    [SwaggerSchema(Description = "Máximo de pontos retornados Exemplo (default: 50)")]
    public int MaxPoints { get; set; } = 500;
}
namespace MeteorologicalHub.Domain.Entities;

public abstract class Equipment
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; protected set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }
}
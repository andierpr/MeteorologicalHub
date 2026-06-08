namespace MeteorologicalHub.Domain.Entities;

public class Measurement
{
    public Guid Id { get; set; }

    public Guid EquipmentId { get; set; }

    public Equipment Equipment { get; set; } = null!;

    public DateTime DateTime { get; set; }

    public decimal Value { get; set; }

    public string Type { get; set; } = string.Empty;
}
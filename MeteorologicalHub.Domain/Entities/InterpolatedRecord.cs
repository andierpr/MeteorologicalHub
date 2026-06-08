namespace MeteorologicalHub.Domain.Entities;

public class InterpolatedRecord
{
    public Guid Id { get; set; }

    public int FarmId { get; set; }
    public int CropId { get; set; }

    public DateTime DateTime { get; set; }
   // public DateTimeOffset DateTime { get; set; }

    public double Value { get; set; }

    public double GridX { get; set; }
    public double GridY { get; set; }
}
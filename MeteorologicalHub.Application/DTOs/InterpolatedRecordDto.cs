namespace MeteorologicalHub.Application.DTOs;

public class InterpolatedRecordDto
{
    public Guid Id { get; set; }

    public int FarmId { get; set; }
    public int CropId { get; set; }

    // ? SEMPRE UTC
    public DateTime DateTime { get; set; }

    public double Value { get; set; }
    public double GridX { get; set; }
    public double GridY { get; set; }
}
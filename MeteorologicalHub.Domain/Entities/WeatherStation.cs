namespace MeteorologicalHub.Domain.Entities;

public class WeatherStation : Equipment
{
    public string StationCode { get; set; } = string.Empty;

    public void ChangeName(string newName)
    {
        Name = newName;
    }
}
namespace MeteorologicalHub.Domain.Entities;

public class RainGauge : Equipment
{
    public decimal Capacity { get; set; }

    public void ChangeName(string newName)
    {
        throw new InvalidOperationException(
            "RainGauge não permite alteração de nome.");
    }
}
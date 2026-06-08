namespace MeteorologicalHub.Domain.Entities;

public class Crop
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public int FarmId { get; private set; }

    public Farm Farm { get; private set; } = null!;

    protected Crop()
    {
    }

    public Crop(string name, int farmId)
    {
        Name = name;
        FarmId = farmId;
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
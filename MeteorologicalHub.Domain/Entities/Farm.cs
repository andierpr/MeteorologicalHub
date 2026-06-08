namespace MeteorologicalHub.Domain.Entities;

public class Farm
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public ICollection<Crop> Crops { get; private set; } =
        new List<Crop>();

    protected Farm() { }

    public Farm(string name)
    {
        Name = name;
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
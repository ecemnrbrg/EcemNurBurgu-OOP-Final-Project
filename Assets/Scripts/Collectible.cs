public class Collectible : IDescribable
{
    private string name;
    private int points;

    public Collectible(string name, int points)
    {
        this.name = name;
        this.points = points;
    }

    public string Name
    {
        get { return name; }
    }

    public int Points
    {
        get { return points; }
    }

    public string GetDescription()
    {
        return $"{name} ({points} points)";
    }
}

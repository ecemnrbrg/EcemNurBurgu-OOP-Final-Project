public class Collectible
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
}

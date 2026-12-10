// DATA CLASS
// A normal C# class (NOT a MonoBehaviour).
// It only keeps the data of a fruit: its name and how many points it gives.
// Every fruit creates one Collectible object with "new" in FruitPickup.Start().
public class Collectible
{
    // Private fields: other classes cannot change them
    private string name;
    private int points;

    // Constructor with parameters: it runs when we write "new Collectible(...)"
    public Collectible(string name, int points)
    {
        this.name = name;
        this.points = points;
    }

    // Properties (get only): other classes can read the values, but cannot change them
    public string Name
    {
        get { return name; }
    }

    public int Points
    {
        get { return points; }
    }
}

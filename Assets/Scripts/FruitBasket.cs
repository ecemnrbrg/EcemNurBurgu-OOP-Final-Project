using System.Collections.Generic;

public class FruitBasket : IDescribable
{
    private List<Collectible> fruits;
    private int capacity;

    public FruitBasket(int capacity)
    {
        this.capacity = capacity;
        fruits = new List<Collectible>();
    }

    public int Count
    {
        get { return fruits.Count; }
    }

    public bool IsFull
    {
        get { return fruits.Count >= capacity; }
    }

    public void Add(Collectible fruit)
    {
        fruits.Add(fruit);
    }

    public void AddSpace(int amount)
    {
        capacity += amount;
    }

    public int CountOf(string fruitName)
    {
        int count = 0;

        foreach (Collectible fruit in fruits)
        {
            if (fruit.Name == fruitName)
            {
                count++;
            }
        }

        return count;
    }

    public int Empty()
    {
        int totalPoints = 0;

        foreach (Collectible fruit in fruits)
        {
            totalPoints += fruit.Points;
        }

        fruits.Clear();
        return totalPoints;
    }

    public string GetDescription()
    {
        return $"{fruits.Count} / {capacity}";
    }
}

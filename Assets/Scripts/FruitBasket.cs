using System.Collections.Generic;

public class FruitBasket : IDescribable
{
    private List<Collectible> fruits;
    private int capacity;
    private int delivered;

    public FruitBasket(int capacity)
    {
        this.capacity = capacity;
        fruits = new List<Collectible>();
        delivered = 0;
    }

    public int Count
    {
        get { return fruits.Count; }
    }

    public int Delivered
    {
        get { return delivered; }
    }

    public bool IsFull
    {
        get { return fruits.Count >= capacity; }
    }

    public void Add(Collectible fruit)
    {
        fruits.Add(fruit);
    }

    public int Empty()
    {
        int totalPoints = 0;

        foreach (Collectible fruit in fruits)
        {
            totalPoints += fruit.Points;
        }

        delivered += fruits.Count;
        fruits.Clear();
        return totalPoints;
    }

    public string GetDescription()
    {
        return $"Basket: {fruits.Count} / {capacity}";
    }
}

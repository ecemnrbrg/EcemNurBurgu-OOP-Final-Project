public class Order : IDescribable
{
    private string fruitName;
    private int amount;
    private int delivered;

    public Order(string fruitName, int amount)
    {
        this.fruitName = fruitName;
        this.amount = amount;
        delivered = 0;
    }

    public string FruitName
    {
        get { return fruitName; }
    }

    public int Amount
    {
        get { return amount; }
    }

    public int Bonus
    {
        get { return amount * 20; }
    }

    public int Delivered
    {
        get { return delivered; }
        set
        {
            if (value < 0)
            {
                delivered = 0;
            }
            else if (value > amount)
            {
                delivered = amount;
            }
            else
            {
                delivered = value;
            }
        }
    }

    public bool IsDone
    {
        get { return delivered == amount; }
    }

    public string GetDescription()
    {
        return $"{fruitName} {delivered} / {amount}";
    }
}

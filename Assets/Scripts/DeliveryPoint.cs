using UnityEngine;

public class DeliveryPoint : FieldItem
{
    [SerializeField] private float orderEnergy = 30f;
    [SerializeField] private string[] fruitNames = { "Apple", "Orange", "Grape" };

    private Order order;
    private int completedOrders;

    public Order CurrentOrder
    {
        get { return order; }
    }

    public int CompletedOrders
    {
        get { return completedOrders; }
    }

    private void Start()
    {
        CreateOrder();
    }

    private void CreateOrder()
    {
        string fruitName = fruitNames[Random.Range(0, fruitNames.Length)];
        int amount = Random.Range(2, 5);
        order = new Order(fruitName, amount);
    }

    public override void Apply(PlayerController player)
    {
        if (player.Basket.Count == 0)
        {
            return;
        }

        base.Apply(player);
        order.Delivered += player.Basket.CountOf(order.FruitName);
        player.Energy += energyAmount * player.Basket.Count;
        player.Score += player.Basket.Empty();

        if (order.IsDone)
        {
            player.Energy += orderEnergy;
            player.Score += order.Bonus;
            completedOrders++;
            CreateOrder();
        }
    }

    public override string GetDescription()
    {
        return $"Market wants: {order.GetDescription()}";
    }
}

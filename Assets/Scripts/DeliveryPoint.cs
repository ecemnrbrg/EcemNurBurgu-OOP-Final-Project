using UnityEngine;

public class DeliveryPoint : FieldItem
{
    public override void Apply(PlayerController player)
    {
        if (player.Basket.Count == 0)
        {
            return;
        }

        base.Apply(player);
        player.Energy += energyAmount * player.Basket.Count;
        player.Score += player.Basket.Empty();
    }

    public override string GetDescription()
    {
        return $"Market: +{energyAmount} energy for every fruit";
    }
}

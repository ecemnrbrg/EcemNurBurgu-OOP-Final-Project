using UnityEngine;

public class Obstacle : FieldItem
{
    public override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.Energy -= energyAmount;
    }

    public override string GetDescription()
    {
        return $"Rock: -{energyAmount} energy";
    }
}

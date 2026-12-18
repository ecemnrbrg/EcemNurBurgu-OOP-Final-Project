using UnityEngine;

public class Obstacle : FieldItem
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.Energy -= energyAmount;
    }
}

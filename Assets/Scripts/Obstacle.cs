using UnityEngine;

// CHILD CLASS of FieldItem (DECREASES THE VALUE)
// A rock on the field. When the farmer bumps into it, the farmer loses energy.
// The touch code is in FieldItem, here we only say what happens.
public class Obstacle : FieldItem
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);            // first do what the base class does (the log)
        player.Energy -= energyAmount; // then take energy (the guard stops it at 0)
    }
}

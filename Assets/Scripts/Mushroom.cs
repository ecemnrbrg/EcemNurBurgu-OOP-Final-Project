using UnityEngine;

public class Mushroom : FieldItem
{
    [SerializeField] private int pointsLost = 20;

    public override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.Energy = player.Energy / 2f;
        player.Score -= pointsLost;
    }

    public override string GetDescription()
    {
        return $"Mushroom: half of your energy, -{pointsLost} points";
    }
}

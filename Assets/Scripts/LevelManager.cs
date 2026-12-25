using UnityEngine;

public class LevelManager : MonoBehaviour, IDescribable
{
    [SerializeField] private PlayerController player;
    [SerializeField] private DeliveryPoint market;
    [SerializeField] private int[] ordersPerLevel = { 2, 3, 4 };

    private int levelIndex;
    private int oldOrders;

    public int LevelNumber
    {
        get { return levelIndex + 1; }
    }

    public int OrdersDone
    {
        get { return market.CompletedOrders - oldOrders; }
    }

    public bool IsLevelDone
    {
        get { return OrdersDone >= ordersPerLevel[levelIndex]; }
    }

    public bool IsLastLevel
    {
        get { return LevelNumber == ordersPerLevel.Length; }
    }

    public void NextLevel()
    {
        levelIndex++;
        oldOrders = market.CompletedOrders;
        player.Energy = player.MaxEnergy;
    }

    public string GetDescription()
    {
        return $"{OrdersDone} / {ordersPerLevel[levelIndex]}";
    }
}

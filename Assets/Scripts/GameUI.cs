using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private DeliveryPoint market;
    [SerializeField] private LevelManager levels;
    [SerializeField] private Slider energyBar;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text levelText;
    [SerializeField] private Text levelOrdersText;
    [SerializeField] private Text basketText;
    [SerializeField] private Text orderText;
    [SerializeField] private Text bonusText;
    [SerializeField] private Slider orderBar;
    [SerializeField] private Image orderIcon;
    [SerializeField] private Sprite[] fruitIcons;
    [SerializeField] private GameObject orderReady;
    [SerializeField] private GameObject marketHint;

    private void Update()
    {
        energyBar.value = player.Energy / player.MaxEnergy;
        scoreText.text = $"{player.Score}";
        levelText.text = $"Level {levels.LevelNumber}";
        levelOrdersText.text = levels.GetDescription();
        basketText.text = player.Basket.GetDescription();
        ShowOrder(market.CurrentOrder);
    }

    private void ShowOrder(Order order)
    {
        int collected = order.Delivered + player.Basket.CountOf(order.FruitName);
        collected = Mathf.Min(collected, order.Amount);
        bool isReady = collected == order.Amount;

        orderText.text = $"{collected} / {order.Amount}";
        orderBar.value = (float)collected / order.Amount;
        bonusText.text = $"+{order.Bonus}";
        orderReady.SetActive(isReady);
        marketHint.SetActive(isReady || player.Basket.IsFull);

        foreach (Sprite icon in fruitIcons)
        {
            if (icon.name == order.FruitName)
            {
                orderIcon.sprite = icon;
            }
        }
    }
}

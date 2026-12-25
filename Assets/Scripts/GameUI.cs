using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private DeliveryPoint market;
    [SerializeField] private Slider energyBar;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text orderText;
    [SerializeField] private Text bonusText;
    [SerializeField] private Image orderIcon;
    [SerializeField] private Sprite[] fruitIcons;
    [SerializeField] private Text basketText;
    [SerializeField] private GameObject basketBubble;
    [SerializeField] private GameObject fullBubble;

    private void Update()
    {
        energyBar.value = player.Energy / player.MaxEnergy;
        scoreText.text = $"{player.Score}";
        ShowOrder(market.CurrentOrder);
        ShowBasket(player.Basket);
    }

    private void ShowOrder(Order order)
    {
        orderText.text = $"{order.Delivered} / {order.Amount}";
        bonusText.text = $"+{order.Bonus}";

        foreach (Sprite icon in fruitIcons)
        {
            if (icon.name == order.FruitName)
            {
                orderIcon.sprite = icon;
            }
        }
    }

    private void ShowBasket(FruitBasket basket)
    {
        basketText.text = basket.GetDescription();
        basketBubble.SetActive(!basket.IsFull);
        fullBubble.SetActive(basket.IsFull);
    }
}

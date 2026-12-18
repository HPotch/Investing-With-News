using TMPro;
using UnityEngine;

public class TopUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI money, day;

    private void Start()
    {
        GameManager.Instance.onMoneyChange += UpdateMoneyText;
        UpdateMoneyText(GameManager.Instance.money);

        DayManager.Instance.onDayListener += UpdateDayText;
        UpdateDayText(DayManager.Instance.currentDay);
    }

    private void UpdateMoneyText(float amount)
    {
        float multiplier = Mathf.Pow(10, GameManager.Instance.moneyDecimals);
        amount = Mathf.Round(amount * multiplier) / multiplier;
        money.text = $"Money: {amount}";
    }

    public void UpdateDayText(int newDay)
    {
        day.text = $"Day {newDay}";
    }
}

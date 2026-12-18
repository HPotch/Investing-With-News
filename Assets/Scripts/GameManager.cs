using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if (!Instance) Instance = this;
        else Destroy(gameObject);
    }

    public float money = 100;
    public int moneyDecimals = 1;

    public delegate void OnMoneyChange(float money);
    public OnMoneyChange onMoneyChange;


    public void AddMoney(float value)
    {
        money += value;      
        onMoneyChange.Invoke(money);
    }
}

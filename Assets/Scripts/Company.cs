using TMPro;
using UnityEngine;

public class Company : MonoBehaviour
{
    [Tooltip("Used for referencing to this company, avoid duplicates!")] public int companyTag = 0;
    public string companyName = "some company";

    [Header("References")]
    [SerializeField] private TextMeshProUGUI nameReference;
    [SerializeField] private TextMeshProUGUI value;
    [SerializeField] private TextMeshProUGUI amount;



    public void UpdateAmount()
    {
        nameReference.text = $"{companyName}";
        amount.text = $"Owned: {CompanyManager.Instance.companies[companyTag]?.amount}";
        value.text = $"Price: {CompanyManager.Instance.companies[companyTag]?.worth}";
    }

    public void Buy(){
        CompanyManager.Instance.companies[companyTag].amount++;
        UpdateAmount();
    }

    public void Sell(){
        CompanyManager.Instance.companies[companyTag].amount = Mathf.Max(CompanyManager.Instance.companies[companyTag].amount - 1, 0);
        UpdateAmount();
    }
}

using TMPro;
using UnityEngine;

public class Company : MonoBehaviour
{
    [Tooltip("Used for referencing to this company, avoid duplicates!")] public int companyTag = 0;
    public string companyName = "some company";

    [Header("References")]
    [SerializeField] private TextMeshProUGUI info;


    public void UpdateAmount()
    {
        info.text = $"{companyName} : {CompanyManager.Instance.companies[companyTag]?.amount}";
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

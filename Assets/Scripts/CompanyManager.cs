using System;
using UnityEngine;

public class CompanyManager : MonoBehaviour
{
    [Serializable]
    public class CompanyInfo
    {
        public int amount = 0;
        public float worth = 1f;
        public string name = "some company";
    }

    public static CompanyManager Instance;

    [SerializeField] public CompanyInfo[] companies;

    public delegate void OnCompanyInfoChanged();
    public OnCompanyInfoChanged onCompanyInfoChanged;

    [SerializeField] private GameObject companyPrefab;
    [SerializeField] private Vector2Int randomStartAmount = new Vector2Int(0, 0);
    [SerializeField] private Vector2 randomStartWorth = new Vector2(5f,20f);
    [SerializeField] private float minWorth = 0.2f;

    public void ChangeWorth(float amount, int companyIndex)
    {
        // Set
        companies[companyIndex].worth += amount;
        companies[companyIndex].worth = CorrectWorth(companies[companyIndex].worth);

        onCompanyInfoChanged.Invoke();
    }

    private float CorrectWorth(float worth)
    {
        // Clamp
        worth = Mathf.Max(worth, minWorth);
        // Round
        float multiplier = Mathf.Pow(10, GameManager.Instance.moneyDecimals);
        worth = Mathf.Round(worth * multiplier) / multiplier;
        return worth;
    }

    private void Awake()
    {
        if (!Instance) Instance = this;
        else Destroy(gameObject);

        int i = 0;
        foreach (CompanyInfo ci in companies)
        {
            Company company = Instantiate(companyPrefab, transform).GetComponent<Company>();
            ci.amount = UnityEngine.Random.Range(randomStartAmount.x, randomStartAmount.y + 1);
            ci.worth = UnityEngine.Random.Range(randomStartWorth.x, randomStartWorth.y);
            ci.worth = CorrectWorth(ci.worth);

            company.companyName = ci.name;
            company.companyTag = i;
            company.UpdateAmount();

            onCompanyInfoChanged += company.UpdateAmount;
            
            i++;
        }

        onCompanyInfoChanged.Invoke();
    }
}
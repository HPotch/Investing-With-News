using System;
using System.Collections.Generic;
using System.Linq;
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

    [SerializeField] public Dictionary<int, CompanyInfo> companies = new Dictionary<int, CompanyInfo>();

    [SerializeField] private GameObject companyPrefab;
    [SerializeField] private Vector2Int randomStartAmount = new Vector2Int(0, 0);
    [SerializeField] private Vector2 randomStartWorth = new Vector2(1f,1f);

    public void ChangeWorth(float amount, int tag)
    {
        companies[tag].worth += amount;
        companies[tag].worth = Mathf.Max(companies[tag].worth, 0f);
    }

    private void Awake()
    {
        if (!Instance) Instance = this;
        else Destroy(gameObject);

        foreach (CompanyInfo ci in companies.Values.ToList())
        {
            Company company = Instantiate(companyPrefab, transform).GetComponent<Company>();
            ci.amount = UnityEngine.Random.Range(randomStartAmount.x, randomStartAmount.y + 1);
            ci.worth = UnityEngine.Random.Range(randomStartWorth.x, randomStartWorth.y);

            company.companyName = ci.name;

            company.UpdateAmount();
        }
    }
}
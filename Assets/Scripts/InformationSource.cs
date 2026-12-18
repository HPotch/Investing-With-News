using TMPro;
using UnityEngine;

public class InformationSource : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI headlineText;
    [SerializeField] private TextMeshProUGUI articleText;

    [Header("Data")]
    public InformationSourceData data;

    public float timePassed = 0.0f;
    public bool hasStockImpactHappened = false;

    private void Start()
    {
        headlineText.text = data.headlineText;
        articleText.text = data.articleText;
    }

    private void Update()
    {
        if (hasStockImpactHappened) return;
        timePassed += Time.deltaTime;
        if (timePassed > DayManager.Instance.dayLength * data.TimeUntilImpact)
            Execute();
    }

    private void Execute()
    {
        hasStockImpactHappened = true;
        foreach (int key in data.stockPriceChanges.Keys)
            CompanyManager.Instance.ChangeWorth(data.stockPriceChanges[key], key);
    }

}

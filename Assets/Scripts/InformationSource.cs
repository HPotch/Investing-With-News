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
        timePassed += Time.deltaTime;
    }

}

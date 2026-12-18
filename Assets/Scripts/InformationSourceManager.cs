using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class InformationSourceManager : MonoBehaviour
{
    // Spawns informationsources
    // Keeps track of their impact

    [Header("References")]
    [SerializeField] private GameObject informationSourcePrefab;
    [SerializeField] private DayManager dayManager;
    [SerializeField] private CompanyManager companyManager;

    [Header("Debug")]
    [SerializeField] private InformationSourceData data;

    private List<InformationSource> infoSourceTimer = new();

    private void Start()
    {
        SpawnInformationSource(data);
    }


    private void SpawnInformationSource(InformationSourceData data)
    {
        GameObject infoSourcePrefab = informationSourcePrefab;
        InformationSource infoSource = infoSourcePrefab.GetComponent<InformationSource>();
        infoSource.data = data;
        infoSourceTimer.Add(infoSource);
        Instantiate(informationSourcePrefab, transform);
    }

    private void Update()
    {
        foreach (InformationSource informationSource in infoSourceTimer)
        {
            if (informationSource.timePassed >= informationSource.data.TimeUntilImpact * dayManager.dayLength && !informationSource.hasStockImpactHappened)
            {
                informationSource.hasStockImpactHappened = true;
                companyManager.ChangeWorth(informationSource.data.stockPriceChange, informationSource.data.companyIndex);
            }
        }
    }

    

}

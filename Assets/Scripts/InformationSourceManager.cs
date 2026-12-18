using System.Collections.Generic;
using UnityEngine;

public class InformationSourceManager : MonoBehaviour
{
    // Spawns informationsources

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
}

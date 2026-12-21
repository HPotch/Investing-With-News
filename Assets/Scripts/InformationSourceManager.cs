using System.Collections.Generic;
using UnityEngine;

public class InformationSourceManager : MonoBehaviour
{
    // Spawns informationsources

    [Header("References")]
    [SerializeField] private GameObject informationSourcePrefab;
    [SerializeField] private DayManager dayManager;
    [SerializeField] private CompanyManager companyManager;

    [Header("Spawn")]
    [SerializeField] private Dictionary<int, InformationSourceData> spawnList = new();

    private void Start()
    {
        DayManager.Instance.onDayListener += CheckForSpawn;
    }

    private void CheckForSpawn(int day)
    {
        foreach (int toSpanwn in spawnList.Keys)
        {
            if (toSpanwn == day) SpawnInformationSource(spawnList[toSpanwn]);
        }
    }

    private void SpawnInformationSource(InformationSourceData data)
    {
        GameObject infoSourcePrefab = informationSourcePrefab;
        InformationSource infoSource = infoSourcePrefab.GetComponent<InformationSource>();
        infoSource.data = data;
        Instantiate(informationSourcePrefab, transform);
    }
}

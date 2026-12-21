using System;
using UnityEngine;

public class InformationSourceManager : MonoBehaviour
{
    // Spawns informationsources

    [Header("References")]
    [SerializeField] private GameObject informationSourcePrefab;

    [Header("Spawn")]
    [SerializeField] SpawnData[] spawnDates;
    

    [Serializable]
    private class SpawnData
    {
        public int day;
        public InformationSourceData data;
    }

    private void Start()
    {
        DayManager.Instance.onDayListener += CheckForSpawn;
    }

    private void CheckForSpawn(int day)
    {
        int i = 0;
        foreach (SpawnData spawnData in spawnDates)
        {
            if (spawnData.day == day) SpawnInformationSource(spawnDates[i].data);
            i++;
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

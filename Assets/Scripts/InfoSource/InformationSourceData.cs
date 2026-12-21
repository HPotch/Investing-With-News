using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InformationSourceData", menuName = "Scriptable Objects/InformationSourceData")]
public class InformationSourceData : ScriptableObject
{
    public string headlineText;
    public string articleText;
  
    public float TimeUntilImpact; // in days
    [SerializeField] public Dictionary<int, float> stockPriceChanges = new Dictionary<int, float>(); // int = index, float = amount
}

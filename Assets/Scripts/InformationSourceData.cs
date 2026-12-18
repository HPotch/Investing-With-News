using UnityEngine;

[CreateAssetMenu(fileName = "InformationSourceData", menuName = "Scriptable Objects/InformationSourceData")]
public class InformationSourceData : ScriptableObject
{
    public string headlineText;
    public string articleText;
  
    public float TimeUntilImpact; // in days
    public float stockPriceChange;
    public int companyIndex;
}

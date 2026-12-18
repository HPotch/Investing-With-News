using TMPro;
using UnityEngine;

public class CurrentDay : MonoBehaviour
{
    private TextMeshProUGUI text;

    [SerializeField] private DayManager dayManager;

    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        dayManager.dayListener += UpdateDayText;
    }

    public void UpdateDayText(int newDay)
    {
        text.text = $"Day {newDay}";
    }
}

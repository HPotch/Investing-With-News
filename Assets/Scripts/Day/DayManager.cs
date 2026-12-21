using UnityEngine;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    private void Awake()
    {
        if (!Instance) Instance = this;
        else Destroy(gameObject);
    }

    [SerializeField] public float dayLength = 20.0f;

    public int currentDay;
    public float currentDayFloat;

    private float t;
    private int previousCurrentDay;

    public delegate void OnDayListener(int day);
    public OnDayListener onDayListener;

    // DEBUG!
    private void Start()
    {
        t = dayLength - 2;
    }

    private void Update()
    {
        t += Time.deltaTime;

        currentDay = (int)Mathf.Floor(t / dayLength);
        currentDayFloat = t / dayLength;

        if (currentDay !=  previousCurrentDay)
            onDayListener.Invoke(currentDay);

        previousCurrentDay = currentDay;
    }
}

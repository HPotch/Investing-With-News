using System;
using UnityEngine;
using static TargetManager;

public class TargetManager : MonoBehaviour
{
    [Serializable]
    public class Target
    {
        public int dayLimit;
        public int totalValue;
    }

    [SerializeField] Target currentTarget;
    [SerializeField] TargetUI targetUI;

    public delegate void OnNewTarget(Target target);
    public OnNewTarget onNewTarget;

    [SerializeField] private float incrementalIncrease;
    [SerializeField] private int dayIncrease;


    private void Start()
    {
        DayManager.Instance.onDayListener += CheckForTargetDeadline;

        currentTarget = CreateNextTarget();
    }

    private Target CreateNextTarget()
    {
        Target newTarget = new();

        newTarget.totalValue = Mathf.RoundToInt(currentTarget.totalValue * incrementalIncrease);
        newTarget.dayLimit = currentTarget.dayLimit + dayIncrease;

        onNewTarget.Invoke(newTarget);
        return newTarget;
    }

    private void CheckForTargetDeadline(int newDay)
    {
        if (newDay == currentTarget.dayLimit)
        {
            if (CompanyManager.Instance.TotalStockValue() < currentTarget.totalValue)
            {

                print("YOU LOSE");

            }
            else
            {
                currentTarget = CreateNextTarget();
                print("Target met!!! creating next target");
            }
        }
    }

}

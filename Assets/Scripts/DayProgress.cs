using UnityEngine;

public class DayProgress : MonoBehaviour
{
    [SerializeField] private RectTransform progress;
    [SerializeField] private float smoothness = 10f;

    private void Update()
    {
        progress.localScale = new Vector3(
            Mathf.Lerp(
                progress.localScale.x,
                Mathf.Repeat(DayManager.Instance.currentDayFloat, 1f),
                smoothness * Time.deltaTime),
            1f,1f);
    }
}

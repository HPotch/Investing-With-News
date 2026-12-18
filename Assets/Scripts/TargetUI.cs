using TMPro;
using UnityEngine;

public class TargetUI : MonoBehaviour
{
    [SerializeField] private Util.Animation buttonAppearAnimation;
    [SerializeField] private TextMeshProUGUI targetText;

    private float animationTimer = 0f;
    [SerializeField] private bool mouseOver = false;

    [SerializeField] private float hiddenPosY;
    [SerializeField] private float visiblePosY;


    private void Awake()
    {
        GetComponent<TargetManager>().onNewTarget += UpdateText;
    }

    private void UpdateText(TargetManager.Target target)
    {
        targetText.text = $"By day {target.dayLimit} own {target.totalValue} in stock value";
    }




    public void MouseOver()
    {
        mouseOver = true;
    }

    public void MouseLeave()
    {
        mouseOver = false;
    }

    private void Update()
    {
        animationTimer = Mathf.Clamp(animationTimer + Time.deltaTime * (mouseOver ? 1f : -1f), 0f, buttonAppearAnimation.time);
        targetText.rectTransform.anchoredPosition = new Vector2(targetText.rectTransform.anchoredPosition.x, Mathf.LerpUnclamped(hiddenPosY, visiblePosY, buttonAppearAnimation.curve.Evaluate(animationTimer / buttonAppearAnimation.time)));
        targetText.color = new Color(targetText.color.r, targetText.color.g, targetText.color.b, Mathf.LerpUnclamped(0, 1, buttonAppearAnimation.curve.Evaluate(animationTimer / buttonAppearAnimation.time)));
    }

}

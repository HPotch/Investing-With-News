using TMPro;
using UnityEngine;

public class Company : MonoBehaviour
{
    [Tooltip("Used for referencing to this company, avoid duplicates!")] public int companyTag = 0;
    public string companyName = "some company";

    [Header("References")]
    [SerializeField] private TextMeshProUGUI nameReference, value, amount;
    [SerializeField] private RectTransform buySellParent;
    [SerializeField] private Util.Animation buttonAppearAnimation;
    [SerializeField] private CameraShake.Shake interactShake;

    private float animationTimer = 0f;
    private bool mouseOver = false;

    public void UpdateAmount()
    {
        nameReference.text = $"{companyName}";
        amount.text = $"Owned: {Info()?.amount}";
        value.text = $"Price: {Info()?.worth}";
    }

    public void Buy(){
        if (GameManager.Instance.money < Info().worth)
        {
            print("not enough money!");
            CameraShake.Instance.StartScreenShake(interactShake);
            return;
        }

        Info().amount++;
        GameManager.Instance.AddMoney(-Info().worth);
        CompanyManager.Instance.onCompanyInfoChanged.Invoke();

    }

    public void Sell(){
        if (Info().amount <= 0)
        {
            print("nothing to sell!");
            CameraShake.Instance.StartScreenShake(interactShake);
            return;
        }
        
        Info().amount = Mathf.Max(Info().amount - 1, 0);
        GameManager.Instance.AddMoney(Info().worth);
        CompanyManager.Instance.onCompanyInfoChanged.Invoke();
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
        buySellParent.localScale = new Vector3(1f, Mathf.LerpUnclamped(0f, 1f, buttonAppearAnimation.curve.Evaluate(animationTimer / buttonAppearAnimation.time)), 1f);
    }

    private CompanyManager.CompanyInfo Info()
    {
        return CompanyManager.Instance.companyInfos[companyTag];
    }
}

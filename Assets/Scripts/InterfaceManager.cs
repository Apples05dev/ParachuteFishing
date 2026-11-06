using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceManager : MonoBehaviour
{
    [SerializeField] private Image _quotaBar;
    [SerializeField] private TextMeshProUGUI _moneyText;

    public void UpdateQuotaBar(float currentMoney, float quota)
    {
        _quotaBar.fillAmount = Mathf.Clamp01(currentMoney / quota);

        _moneyText.text = $"${currentMoney} / ${quota}";
    }
}

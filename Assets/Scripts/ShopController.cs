using UnityEngine;
using System;
using UnityEngine.UI;
using Zenject;

public class ShopController : MonoBehaviour
{
    private int upgradeSpeedPrice = 15;
    private int upgradeIncomePrice = 10;
    private float speedBonus = 2;
    private int incomeBonus = 2;

    public event Action upgradeSpeedButtonClicked;
    public event Action upgradeIncomeButtonClicked;
    public event Action closeButtonClicked;

    [SerializeField] private Button incomeButton;
    [SerializeField] private Button speedButton;

    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(PermanentBonuses container)
    {
        bonusContainer = container;
    }

    public int GetIncomeBonus()
    {
        return incomeBonus;
    }
    public float GetSpeedBonus()
    {
        return speedBonus;
    }
    public int GetUpgradeSpeedPrice()
    {
        return upgradeSpeedPrice;
    }

    public int GetUpgradeIncomePrice()
    {
        return upgradeIncomePrice;
    }
    private void Start()
    {
        CheckButtons();
    }

    public void CheckButtons()
    {
        if (bonusContainer.GetBonuses().ContainsKey("speed"))
        {
            speedButton.interactable = false;
        }
        if (bonusContainer.GetBonuses().ContainsKey("income"))
        {
            incomeButton.interactable = false;
        }
    }
    public void UpgradeSpeedButtonClicked()
    {

        upgradeSpeedButtonClicked.Invoke();

    }

    public void UpgradeIncomeButtonClicked()
    {

        upgradeIncomeButtonClicked.Invoke();

    }

    public void CloseButtonClicked()
    {
        gameObject.SetActive(false);
        closeButtonClicked.Invoke();
    }
}

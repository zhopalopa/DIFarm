using UnityEngine;
using System;
using UnityEngine.UI;
using Zenject;

public class ShopController : MonoBehaviour
{
    public int upgradeSpeedPrice = 15;
    public int upgradeIncomePrice = 10;
    public float speedBonus = 2;
    public int incomeBonus = 2;

    public event Action upgradeSpeedButtonClicked;
    public event Action upgradeIncomeButtonClicked;
    public event Action closeButtonClicked;

    public Button incomeButton;
    public Button speedButton;

    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(PermanentBonuses container)
    {
        bonusContainer = container;
    }

    private void Start()
    {
        CheckButtons();
    }

    public void CheckButtons()
    {
        if (bonusContainer.bonuses.ContainsKey("speed"))
        {
            speedButton.interactable = false;
        }
        if (bonusContainer.bonuses.ContainsKey("income"))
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

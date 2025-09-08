using System;
using UnityEngine;
using Zenject;

public class Wallet : MonoBehaviour
{
    public int amount = 0;
    private Farm building;
    public event Action AmountChanged;
    public event Action upgradeSpent;
    public event Action upgradeSpeedBonusSpent;
    public event Action upgradeIncomeBonusSpent;
    public UIController uIController;

    [Inject]
    private void Construct(Farm sourceBuilding)
    {
        building = sourceBuilding;
    }

    [Inject]
    private void Construct(UIController controller)
    {
        uIController = controller;
    }

    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(PermanentBonuses container)
    {
        bonusContainer = container;
    }
    public void buildingStateChanged()
    {
        int incomeMultiplyer = 1;
        if (bonusContainer.bonuses.ContainsKey("income"))
        {
            incomeMultiplyer = incomeMultiplyer * (int)bonusContainer.bonuses["income"];
        }
        amount += building.income * incomeMultiplyer;
        AmountChanged.Invoke();
    }

    public void upgradeClicked()
    {
        if(amount >= building.upgradePrice)
        {
            amount -= building.upgradePrice;
            AmountChanged.Invoke();
            upgradeSpent.Invoke();
        }
        
    }

    public void buySpeedBonusClicked()
    {
        if (amount >= uIController.shopPanel.GetComponent<ShopController>().upgradeSpeedPrice)
        {
            amount -= uIController.shopPanel.GetComponent<ShopController>().upgradeSpeedPrice;
            AmountChanged.Invoke();
            upgradeSpeedBonusSpent.Invoke();
        }

    }

    public void buyIncomeBonusClicked()
    {
        if (amount >= uIController.shopPanel.GetComponent<ShopController>().upgradeIncomePrice)
        {
            amount -= uIController.shopPanel.GetComponent<ShopController>().upgradeIncomePrice;
            AmountChanged.Invoke();
            upgradeIncomeBonusSpent.Invoke();
        }

    }
}

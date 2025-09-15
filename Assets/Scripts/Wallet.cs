using System;
using UnityEngine;
using Zenject;

public class Wallet : MonoBehaviour
{
    private int amount = 0;
    private Farm building;
    public event Action AmountChanged;
    public event Action upgradeSpent;
    public event Action upgradeSpeedBonusSpent;
    public event Action upgradeIncomeBonusSpent;
    [SerializeField] private UIController uIController;
    private PermanentBonuses bonusContainer;


    [Inject]
    private void Construct(Farm sourceBuilding, UIController controller, PermanentBonuses container)
    {
        building = sourceBuilding;
        uIController = controller;
        bonusContainer = container;

    }

    public int GetAmount()
    {
        return amount;
    }
    
    public void buildingStateChanged()
    {
        int incomeMultiplyer = 1;
        if (bonusContainer.GetBonuses().ContainsKey("income"))
        {
            incomeMultiplyer = incomeMultiplyer * (int)bonusContainer.GetBonuses()["income"];
        }
        amount += building.GetIncome() * incomeMultiplyer;
        AmountChanged.Invoke();
    }

    public void upgradeClicked()
    {
        print(amount);
        if(amount >= building.GetUpgradePrice())
        {
            amount -= building.GetUpgradePrice();
            AmountChanged.Invoke();
            upgradeSpent.Invoke();
        }
        
    }

    public void buySpeedBonusClicked()
    {
        if (amount >= uIController.GetShopPanel().GetComponent<ShopController>().GetUpgradeSpeedPrice())
        {
            amount -= uIController.GetShopPanel().GetComponent<ShopController>().GetUpgradeSpeedPrice();
            AmountChanged.Invoke();
            upgradeSpeedBonusSpent.Invoke();
        }

    }

    public void buyIncomeBonusClicked()
    {
        if (amount >= uIController.GetShopPanel().GetComponent<ShopController>().GetUpgradeIncomePrice())
        {
            amount -= uIController.GetShopPanel().GetComponent<ShopController>().GetUpgradeIncomePrice();
            AmountChanged.Invoke();
            upgradeIncomeBonusSpent.Invoke();
        }

    }
}

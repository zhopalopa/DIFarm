using System;
using UnityEngine;
using Zenject;

public class Wallet : MonoBehaviour
{
    public int amount = 0;
    private Farm building;
    public event Action AmountChanged;
    public event Action upgradeSpent;

    [Inject]
    private void Construct(Farm sourceBuilding)
    {
        building = sourceBuilding;
    }


    public void buildingStateChanged()
    {
        
        amount += building.income;
        print(amount);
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
}

using UnityEngine;
using System;
public class Farm : MonoBehaviour
{
    private int level = 1;
    private int income = 2;
    private int upgradePrice = 5;
    private IncomeGenerator generator;
    public event Action farmUpgraded;
   
    void Start()
    {
   
        generator = GetComponent<IncomeGenerator>();
    }

    public int GetUpgradePrice()
    {
        return upgradePrice;
    }
    public int GetIncome()
    {
        return income;
    }

    public IncomeGenerator GetGenerator()
    {
        return generator;
    }
    public void upgrade()
    {
        level++;
        income++;
        upgradePrice = upgradePrice * 2;
        farmUpgraded.Invoke();
    }



}

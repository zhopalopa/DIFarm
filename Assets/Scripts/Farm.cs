using UnityEngine;
using System;
public class Farm : MonoBehaviour
{
    public int level = 1;
    public int income = 2;
    public int upgradePrice = 5;
    public IncomeGenerator generator;
    public event Action farmUpgraded;
   
    void Start()
    {
   
        generator = GetComponent<IncomeGenerator>();
    }

    public void upgrade()
    {
        level++;
        income++;
        upgradePrice = upgradePrice * 2;
        farmUpgraded.Invoke();
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

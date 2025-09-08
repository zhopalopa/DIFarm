using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InfoText : MonoBehaviour
{
    public string type;
    public Text text;

    private Hero hero;

    [Inject]
    private void Construct(Hero farmer)
    {
        hero = farmer;
    }

    private Farm building;

    [Inject]
    private void Construct(Farm sourceBuilding)
    {
        building = sourceBuilding;
    }
    void Start()
    {
        text = GetComponent<Text>();
      
    }

    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(PermanentBonuses container)
    {
        bonusContainer = container;
    }

    public void updateText()
    {
        switch (type)
        {
            case "amount":
                text.text = hero.wallet.amount.ToString();
                break;
            case "income":
                int incomeMultiplyer = 1;
                if (bonusContainer.bonuses.ContainsKey("income"))
                {
                    incomeMultiplyer = incomeMultiplyer * (int)bonusContainer.bonuses["income"];
                }
                int income = building.income * incomeMultiplyer;
                text.text = income.ToString(); 
                break;
            case "price":
                text.text = building.upgradePrice.ToString();
                break;
            default:
                break;
                
        }
    }
}

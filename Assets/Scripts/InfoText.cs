using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InfoText : MonoBehaviour
{
    [SerializeField] private string type;
    [SerializeField] private Text text;

    private Hero hero;
    private Farm building;
    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(Hero farmer, Farm sourceBuilding, PermanentBonuses container)
    {
        hero = farmer;
        building = sourceBuilding;
        bonusContainer = container;
    }




    void Start()
    {
        text = GetComponent<Text>();
      
    }

   


    public void updateText()
    {
        switch (type)
        {
            case "amount":
                text.text = hero.getWallet().GetAmount().ToString();
                break;
            case "income":
                int incomeMultiplyer = 1;
                if (bonusContainer.GetBonuses().ContainsKey("income"))
                {
                    incomeMultiplyer = incomeMultiplyer * (int)bonusContainer.GetBonuses()["income"];
                }
                int income = building.GetIncome() * incomeMultiplyer;
                text.text = income.ToString(); 
                break;
            case "price":
                text.text = building.GetUpgradePrice().ToString();
                break;
            default:
                break;
                
        }
    }
}

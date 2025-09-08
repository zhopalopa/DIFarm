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

    public void updateText()
    {
        switch (type)
        {
            case "amount":
                text.text = hero.wallet.amount.ToString();
                break;
            case "income":
                text.text = building.income.ToString(); 
                break;
            case "price":
                text.text = building.upgradePrice.ToString();
                break;
            default:
                break;
                
        }
    }
}

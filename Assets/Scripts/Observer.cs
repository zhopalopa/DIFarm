using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Observer : MonoBehaviour
{
    [SerializeField] private List<InfoText> texts;
    private Farm building;
    private Hero hero;
    private UIController uIController;
    private GameController gameController;
    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(Farm sourceBuilding, Hero farmer, UIController controller, GameController gController, PermanentBonuses container)
    {
        building = sourceBuilding;
        hero = farmer;
        uIController = controller;
        gameController = gController;
        bonusContainer = container;
    }

    

    void Start()
    {
        uIController.upradeButtonClicked += UpgradeClicked;
        hero.getWallet().upgradeSpent += UpgradeSpent;
        building.farmUpgraded += UpdateTexts;
        hero.getWallet().AmountChanged += UpdateTexts;
        building.GetGenerator().StateChanged += BuildingStateChanged;
        uIController.shopButtonClicked += shopClicked;
        uIController.GetShopPanel().GetComponent<ShopController>().closeButtonClicked += shopClosed;
        uIController.GetShopPanel().GetComponent<ShopController>().upgradeSpeedButtonClicked += BuySpeedBonus;
        uIController.GetShopPanel().GetComponent<ShopController>().upgradeIncomeButtonClicked += BuyIncomeBonus;
        hero.getWallet().upgradeSpeedBonusSpent += SpeedBonusBought;
        hero.getWallet().upgradeIncomeBonusSpent += IncomeBonusBought;

    }

    private void UpgradeClicked()
    {
        hero.getWallet().upgradeClicked();

    }

    private void UpgradeSpent()
    {
        building.upgrade();
    }

    private void UpdateTexts()
    {
        foreach(InfoText text in texts)
        {
            print("updated");
            text.updateText();
        }
    }

    private void BuildingStateChanged()
    {
        hero.getWallet().buildingStateChanged();
    }

    private void BuySpeedBonus()
    {
        hero.getWallet().buySpeedBonusClicked();
    }
    
    private void BuyIncomeBonus()
    {
        hero.getWallet().buyIncomeBonusClicked();
    }

    private void SpeedBonusBought()
    {
        bonusContainer.IncreaseSpeed(uIController.GetShopPanel().GetComponent<ShopController>().GetSpeedBonus());
        uIController.GetShopPanel().GetComponent<ShopController>().CheckButtons();
    }

    private void IncomeBonusBought()
    {
        bonusContainer.IncreaseIncome(uIController.GetShopPanel().GetComponent<ShopController>().GetIncomeBonus());
        uIController.GetShopPanel().GetComponent<ShopController>().CheckButtons();
    }


    private void shopClicked()
    {
        gameController.PauseGame();
    }

    private void shopClosed()
    {
        gameController.UnpauseGame();
    }


}

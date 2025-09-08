using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Observer : MonoBehaviour
{
    public List<InfoText> texts;
    private Farm building;

    [Inject]
    private void Construct(Farm sourceBuilding)
    {
        building = sourceBuilding;
    }

    private Hero hero;

    [Inject]
    private void Construct(Hero farmer)
    {
        hero = farmer;
    }

    private UIController uIController;

    [Inject]
    private void Construct(UIController controller)
    {
        uIController = controller;
    }

    private GameController gameController;

    [Inject]
    private void Construct(GameController controller)
    {
        gameController = controller;
    }

    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(PermanentBonuses container)
    {
        bonusContainer = container;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uIController.upradeButtonClicked += UpgradeClicked;
        hero.wallet.upgradeSpent += UpgradeSpent;
        building.farmUpgraded += UpdateTexts;
        hero.wallet.AmountChanged += UpdateTexts;
        building.generator.StateChanged += BuildingStateChanged;
        uIController.shopButtonClicked += shopClicked;
        uIController.shopPanel.GetComponent<ShopController>().closeButtonClicked += shopClosed;
        uIController.shopPanel.GetComponent<ShopController>().upgradeSpeedButtonClicked += BuySpeedBonus;
        uIController.shopPanel.GetComponent<ShopController>().upgradeIncomeButtonClicked += BuyIncomeBonus;
        hero.wallet.upgradeSpeedBonusSpent += SpeedBonusBought;
        hero.wallet.upgradeIncomeBonusSpent += IncomeBonusBought;

    }

    private void UpgradeClicked()
    {
        hero.wallet.upgradeClicked();

    }

    private void UpgradeSpent()
    {
        building.upgrade();
    }

    private void UpdateTexts()
    {
        foreach(InfoText text in texts)
        {
            text.updateText();
        }
    }

    private void BuildingStateChanged()
    {
        hero.wallet.buildingStateChanged();
    }

    private void BuySpeedBonus()
    {
        hero.wallet.buySpeedBonusClicked();
    }
    
    private void BuyIncomeBonus()
    {
        hero.wallet.buyIncomeBonusClicked();
    }

    private void SpeedBonusBought()
    {
        bonusContainer.IncreaseSpeed(uIController.shopPanel.GetComponent<ShopController>().speedBonus);
        uIController.shopPanel.GetComponent<ShopController>().CheckButtons();
    }

    private void IncomeBonusBought()
    {
        bonusContainer.IncreaseIncome(uIController.shopPanel.GetComponent<ShopController>().incomeBonus);
        uIController.shopPanel.GetComponent<ShopController>().CheckButtons();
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

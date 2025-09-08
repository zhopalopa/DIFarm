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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uIController.upradeButtonClicked += UpgradeClicked;
        hero.wallet.upgradeSpent += UpgradeSpent;
        building.farmUpgraded += UpdateTexts;
        hero.wallet.AmountChanged += UpdateTexts;
        building.generator.StateChanged += BuildingStateChanged;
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
    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;
using System;
public class UIController : MonoBehaviour
{
    public event Action upradeButtonClicked;
    public event Action shopButtonClicked;

    [SerializeField] private GameObject shopPanel;


    public GameObject GetShopPanel()
    {
        return shopPanel;
    }
    public void UpgradeButtonClicked()
    {
       
          upradeButtonClicked.Invoke();
        
    }

    public void ShopButtonClicked()
    {
        shopPanel.SetActive(true);
        shopButtonClicked.Invoke();
    }
}

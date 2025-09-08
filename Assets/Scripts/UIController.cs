using UnityEngine;
using System;
public class UIController : MonoBehaviour
{
    public event Action upradeButtonClicked;
    public event Action shopButtonClicked;

    public GameObject shopPanel;
   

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

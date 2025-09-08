using UnityEngine;
using System;
public class UIController : MonoBehaviour
{
    public event Action upradeButtonClicked;
 

   

    public void UpgradeButtonClicked()
    {
       
          upradeButtonClicked.Invoke();
        
    }
}

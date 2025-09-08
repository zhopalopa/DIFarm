using UnityEngine;
using System.Collections;
using System;
public class IncomeGenerator : MonoBehaviour
{


    public event Action StateChanged; 
    private void Start()
    {
        generateIncome();
    }

    public void generateIncome()
    {
        StartCoroutine(generateWithDelay(1f));
    }

    IEnumerator generateWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StateChanged.Invoke();
        generateIncome();
    }


}

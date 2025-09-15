using UnityEngine;
using System.Collections;
using System;
using Zenject;
public class IncomeGenerator : MonoBehaviour
{


    public event Action StateChanged;

    private PermanentBonuses bonusContainer;

    [Inject]
    private void Construct(PermanentBonuses container)
    {
        bonusContainer = container;
    }
    private void Start()
    {
        generateIncome();
    }

    public void generateIncome()
    {
        float speedMultipyer = 1f;
        if (bonusContainer.GetBonuses().ContainsKey("speed"))
        {
            speedMultipyer = speedMultipyer / bonusContainer.GetBonuses()["speed"];
        }
        StartCoroutine(generateWithDelay(1f * speedMultipyer));
    }

    IEnumerator generateWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StateChanged.Invoke();
        generateIncome();
    }


}

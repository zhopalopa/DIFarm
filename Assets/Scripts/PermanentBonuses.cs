using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PermanentBonuses : MonoBehaviour
{
    public Dictionary<string, float> bonuses = new Dictionary<string, float>();

    public void IncreaseSpeed(float speed)
    {
        if (!bonuses.ContainsKey("speed"))
        {
            bonuses.Add("speed", speed);
        }
        else
        {
            bonuses["speed"] = bonuses["speed"] * speed;
        }
    }

    public void IncreaseIncome(int income)
    {
        if (!bonuses.ContainsKey("income"))
        {
            bonuses.Add("income", income);
        }
        else
        {
            bonuses["income"] = bonuses["income"] * income;
        }
    }

}
